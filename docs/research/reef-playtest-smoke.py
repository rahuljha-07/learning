"""Run DOM interaction checks in a local Chromium executable."""

import argparse
from pathlib import Path
import subprocess
import tempfile
from urllib.parse import urlencode


CHECKS = r"""
(() => {
  const checks = new URLSearchParams(location.search);
  const get = id => document.getElementById(id);
  const result = document.createElement("output");
  result.id = "smoke-result";
  try {
    function assert(condition, message) {
      if (!condition) throw new Error(message);
    }

    function visible(id) {
      return !get(id).hidden;
    }

    function click(id) {
      assert(visible(id) && !get(id).disabled, id + " must be available");
      get(id).click();
    }

    const tubes = [...document.querySelectorAll(".tube")];
    function pour(from, to) {
      tubes[from].click();
      tubes[to].click();
    }

    function layout() {
      return tubes.map(tube => tube.getAttribute("aria-label")).join("|");
    }

    if (checks.get("check") === "setup") {
      assert(visible("setup") && !visible("study"), "setup should be visible");
      assert(document.querySelectorAll(".launch").length === 4, "setup should offer four assignments");
    } else if (checks.get("check") === "restore") {
      assert(get("level-title").textContent === "Puzzle 2", "completion should survive reload");
      assert(get("balance").textContent === "10 coins", "coins should survive reload");
      click("open-reef");
      assert(document.querySelector('[data-slot="right"] .form').classList.contains("kelp"),
        "object and slot should survive reload");
    } else {
      const reef = checks.get("variant") === "reef";
      assert(visible("study") && visible("puzzle"), "puzzle should open");
      assert(!visible("open-reef"), "reef should be locked before a solve");
      assert(get("level-title").textContent === "Puzzle 1", "new run should start at puzzle 1");
      assert(get("balance").textContent === "0 coins", "new run should clear the reward");
      assert(document.documentElement.scrollWidth <= innerWidth, "content must fit width");
      const opening = layout();
      pour(0, 1);
      assert(layout() === opening, "invalid pour mutated the board");
      assert(get("puzzle-message").textContent.includes("full"), "invalid move should have feedback");
      tubes[2].click();
      assert(layout() !== opening, "legal pour did not update the board");
      click("undo");
      assert(layout() === opening, "undo did not restore the board");
      pour(0, 2);
      window.confirm = () => true;
      click("restart");
      assert(layout() === opening, "restart did not restore initial layout");

      const solution = checks.get("board") === "1"
        ? [[0, 2], [1, 2], [1, 0], [1, 2], [0, 1]]
        : [[0, 2], [1, 0], [1, 2], [0, 1], [0, 2]];
      for (const [from, to] of solution) pour(from, to);
      assert(visible("result") && !visible("puzzle"), "first solve should show completion");
      assert(get("balance").textContent === "10 coins", "first solve should earn 10 coins");
      assert(visible("reward-reef") === reef && visible("open-reef") === reef, "incorrect variant routing");

      if (reef) {
        click("reward-reef");
        const right = document.querySelector('[data-slot="right"]');
        const left = document.querySelector('[data-slot="left"]');
        assert(right.disabled && left.disabled, "select an object before choosing a site");
        document.querySelector('[data-object="kelp"]').click();
        assert(!right.disabled && !left.disabled, "both placements must be possible");
        right.click();
        assert(right.querySelector(".form").classList.contains("kelp"), "chosen kelp was not placed");
        assert(!left.querySelector(".form").classList.contains("kelp"), "unchosen site changed");
        assert(right.disabled && left.disabled, "first reward must grant one placement");
        click("leave-reef");
        click("open-reef");
        assert(right.querySelector(".form").classList.contains("kelp"), "object missing on revisit");
        click("leave-reef");
      } else {
        click("next");
        assert(!visible("reef-panel"), "control must omit restoration");
      }

      assert(visible("puzzle") && get("level-title").textContent === "Puzzle 2", "next puzzle missing");
      if (checks.get("check") === "full") {
        for (const [from, to] of [[0, 2], [1, 0], [1, 2]]) pour(from, to);
        assert(get("balance").textContent === "20 coins", "second reward should also be granted");
        click("next");
        assert(visible("end"), "session end missing");
      }
    }
    result.textContent = "PASS";
  } catch (error) {
    result.textContent = error.message;
  }
  document.body.append(result);
})();
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("chromium", help="Path to a local Chromium or Chrome Headless Shell")
    args = parser.parse_args()
    source = Path(__file__).with_name("reef-playtest.html").read_text(encoding="utf-8")

    with tempfile.TemporaryDirectory(prefix="reef-playtest-") as scratch:
        directory = Path(scratch)
        page = directory / "index.html"
        page.write_text(source.replace("</body>", f"<script>{CHECKS}</script></body>"), encoding="utf-8")
        cases = [
            ("moderator setup", {"check": "setup"}),
            ("reef board 1 placement and revisit", {"variant": "reef", "board": "1", "fresh": "1"}),
            ("reef board 1 persisted after Chromium relaunch", {"variant": "reef", "board": "1", "check": "restore"}),
            ("reef board 1 reset", {"variant": "reef", "board": "1", "fresh": "1", "check": "full"}),
            ("reef board 2 full flow", {"variant": "reef", "board": "2", "fresh": "1", "check": "full"}),
            ("plain board 1 full flow", {"variant": "plain", "board": "1", "fresh": "1", "check": "full"}),
            ("plain board 2 full flow", {"variant": "plain", "board": "2", "fresh": "1", "check": "full"}),
        ]
        for name, query in cases:
            process = subprocess.run(
                [
                    args.chromium,
                    "--headless",
                    "--disable-gpu",
                    "--disable-background-networking",
                    "--window-size=320,640",
                    f"--user-data-dir={directory / 'profile'}",
                    "--dump-dom",
                    page.as_uri() + "?" + urlencode(query),
                ],
                capture_output=True,
                text=True,
                timeout=20,
                check=False,
            )
            marker = '<output id="smoke-result">'
            if process.returncode or marker + "PASS</output>" not in process.stdout:
                detail = process.stdout.partition(marker)[2].partition("</output>")[0]
                raise SystemExit(f"FAIL: {name}: {detail or process.stderr.strip()}")
            print(f"PASS: {name}")
        print(f"PASS: {len(cases)} Chromium smoke cases")


if __name__ == "__main__":
    main()
