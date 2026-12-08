import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from tools.append_levels import append_file, build_expansion
from tools.levels import PATH, canonical_with_color_relabeling, verify_catalog


class CatalogExpansionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.original_bytes = PATH.read_bytes()
        cls.original = json.loads(cls.original_bytes)
        cls.options = {
            "count": 3,
            "color_count": 4,
            "seed": 73,
            "minimum_pours": 10,
            "maximum_pours": 14,
            "max_attempts": 200,
        }

    def test_expansion_preserves_the_entire_base_and_appends_stable_solvable_ids(self):
        result = build_expansion(self.original, **self.options)

        self.assertEqual(self.original["levels"], result["levels"][:100])
        self.assertEqual(self.original["version"], result["version"])
        self.assertEqual(self.original["seed"], result["seed"])
        self.assertEqual(["v1-0101", "v1-0102", "v1-0103"],
                         [level["id"] for level in result["levels"][100:]])
        self.assertEqual(103, verify_catalog(result))
        self.assertEqual(self.original_bytes, PATH.read_bytes())
        self.assertEqual(result, build_expansion(self.original, **self.options))

    def test_new_levels_are_unique_under_color_renaming_and_in_difficulty_order(self):
        result = build_expansion(self.original, **self.options)
        new_levels = result["levels"][100:]
        seen = set()
        for level in self.original["levels"][40:] + new_levels:
            state = [tube["colors"] for tube in level["tubes"]]
            key = canonical_with_color_relabeling(state, [1, 2, 3, 4])
            if level in new_levels:
                self.assertNotIn(key, seen)
            seen.add(key)

        pours = [level["minimum_pours"] for level in new_levels]
        self.assertEqual(sorted(pours), pours)
        self.assertTrue(all(10 <= count <= 14 for count in pours))

    def test_generation_budget_failure_leaves_no_candidate_file(self):
        with TemporaryDirectory() as directory:
            output = Path(directory) / "candidate.json"
            options = {**self.options, "minimum_pours": 80, "maximum_pours": 81, "max_attempts": 3}
            with self.assertRaisesRegex(ValueError, "Generation budget found"):
                append_file(PATH, output, **options)
            self.assertFalse(output.exists())

    def test_existing_file_and_accepted_catalog_are_protected(self):
        with TemporaryDirectory() as directory:
            output = Path(directory) / "candidate.json"
            output.write_text("prior output", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "new output path"):
                append_file(PATH, output, **self.options)
            self.assertEqual("prior output", output.read_text(encoding="utf-8"))

        with self.assertRaisesRegex(ValueError, "new output path"):
            append_file(PATH, PATH, **self.options)
        self.assertEqual(self.original_bytes, PATH.read_bytes())
