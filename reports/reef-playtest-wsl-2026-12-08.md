# Reef playtest on Windows from WSL

## Open the prototype

Run these commands in the Ubuntu WSL terminal and leave it open during the session.

```bash
cd ~/project/water-sort
python3 -m http.server 8765 --bind 127.0.0.1 --directory docs/research
```

Open [the moderator setup](http://127.0.0.1:8765/reef-playtest.html) in Windows Edge or Chrome. Keep the same browser profile and `http://127.0.0.1:8765` address for reload checks. Stop the server with Ctrl+C when finished. WSL's local forwarding allows Windows to reach this listener without moving the repo. [Microsoft WSL networking](https://learn.microsoft.com/en-us/windows/wsl/networking) · [MDN storage behavior](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)

For direct file access, run `explorer.exe .` from `docs/research` and open `reef-playtest.html` with Edge or Chrome. The active installation exposes the file at the path printed by `wslpath -w "$PWD/docs/research/reef-playtest.html"` from the repository root. The file path worked in this Edge installation. Use HTTP when a consistent browser origin matters because storage behavior for file URLs varies by browser. [Microsoft WSL file access](https://learn.microsoft.com/en-us/windows/wsl/filesystems) · [MDN localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)

## Moderator flow

1. Choose the assigned condition and board on the setup screen before handing over the device. A is the reef version and B is the plain version. Each launch link resets that condition and board. Return to the address without query parameters to launch the next condition.
2. Let the player explore. In A, the first solve shows **Visit reef**. The player chooses Coral or Kelp, then a site, then **Continue**. The **Reef** button can revisit the result. In B, **Continue** goes straight to the second puzzle. Both versions award 10 demo coins per solve.
3. For a moderator dry run, A Board 1 can be solved with tubes 1→3, 2→3, 2→1, 2→3 and 1→2. After placing an object and continuing, reload the page. Puzzle 2 and the placed object should still be there. The browser retains completion and placement. Any partial moves on the current board reset on reload.
4. For the study, use the prescribed order and board counterbalancing. Ask the questions before explaining restoration and record the elapsed times and unaided answers locally. The commercial comparison runs separately on its official app. [Full comparative protocol](../docs/research/COMPETITOR_ANALYSIS.md)

## Executed on December 8, 2026

Ubuntu-22.04 under WSL2, kernel `6.18.58.1-microsoft-standard-WSL2`, NAT mode. Python 3.10.12, Linux Chrome for Testing 159.0.8154.6 and Windows Edge 158.0.4370.61.

```bash
python3 docs/research/reef-playtest-smoke.py ~/.cache/ms-playwright/chromium_headless_shell-1255/chrome-headless-shell-linux64/chrome-headless-shell
```

```text
PASS: moderator setup
PASS: reef board 1 placement and revisit
PASS: reef board 1 persisted after Chromium relaunch
PASS: reef board 1 reset
PASS: reef board 2 full flow
PASS: plain board 1 full flow
PASS: plain board 2 full flow
PASS: 7 Chromium smoke cases
```

The launch command above bound port 8765 exclusively to `127.0.0.1` according to `ss -ltnp 'sport = :8765'`. Windows-native `curl.exe` received HTTP 200 and the same SHA-256 as the source HTML.

```bash
curl.exe --noproxy '*' --silent --show-error --fail --max-time 8 -I http://127.0.0.1:8765/reef-playtest.html
curl.exe --noproxy '*' --silent --show-error --fail --max-time 8 http://127.0.0.1:8765/reef-playtest.html | sha256sum
sha256sum docs/research/reef-playtest.html docs/research/reef-playtest-smoke.py
```

Prototype SHA-256 `9b9053bc70d3c7ccd4b3ab01d4edec4dbb61194e237e80bfbf2124dea1b0f93e`. Smoke runner SHA-256 `a1837d1b1b46da8d794b2cdb686ade8d58c3c2aa27db9d785b849288b617ac46`. Both match the original evidence.

Windows PowerShell launched the installed `C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe` with temporary profiles. The actual file at port 8765 rendered the moderator heading. A separate temporary copy included only the existing smoke runner's JavaScript assertions and was loaded over WSL loopback on port 8766 and directly through a UNC file URL. Each case launched Edge through `Start-Process -Wait -PassThru` with stdout redirected for assertion capture. The browser flags were `--headless=new --disable-gpu --disable-background-networking --disable-background-mode --disable-component-update --disable-sync --no-first-run --no-default-browser-check --window-size=320,640 --dump-dom --user-data-dir="<temporary profile>"`. Cases for the same transport reused that transport's profile. Both fixtures and profiles were temporary.

```text
PASS: HTTP moderator setup
PASS: HTTP reef condition place and revisit
PASS: HTTP restoration persisted after Edge relaunch
PASS: HTTP plain condition 2 full flow
PASS: UNC file reef condition place and revisit
PASS: UNC file restoration persisted after Edge relaunch
6/6 Windows Edge cases passed
```

These runs verify automatic browser interactions and storage on the tested machine. Moderated sessions, target phone preflight and hands-on comparator observations remain open. No prototype files needed changes.
