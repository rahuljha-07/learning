import unittest
from copy import deepcopy

from tools.levels import canonical_with_color_relabeling, verify_catalog


class CatalogValidationTests(unittest.TestCase):
    def setUp(self):
        self.level = {
            "id": "v1-0001",
            "capacity": 4,
            "tubes": [
                {"colors": [1, 1, 2, 2]},
                {"colors": [2, 2, 1, 1]},
                {"colors": []},
                {"colors": []},
            ],
            "solution": [
                {"from": 0, "to": 2},
                {"from": 1, "to": 0},
                {"from": 1, "to": 2},
            ],
            "minimum_pours": 3,
        }
        self.catalog = {"version": 1, "seed": 1, "levels": [self.level]}

    def test_complete_solution(self):
        self.assertEqual(1, verify_catalog(self.catalog))

    def test_empty_catalog_fails(self):
        self.catalog["levels"] = []
        with self.assertRaisesRegex(ValueError, "must contain levels"):
            verify_catalog(self.catalog)

    def test_negative_move_index_fails(self):
        self.level["solution"][-1]["to"] = -2
        with self.assertRaisesRegex(ValueError, "solution step 3 is illegal"):
            verify_catalog(self.catalog)

    def test_out_of_range_move_index_fails(self):
        self.level["solution"][-1]["to"] = 4
        with self.assertRaisesRegex(ValueError, "solution step 3 is illegal"):
            verify_catalog(self.catalog)

    def test_boolean_move_index_fails(self):
        self.level["solution"][0]["from"] = False
        with self.assertRaisesRegex(ValueError, "integer tube indices"):
            verify_catalog(self.catalog)

    def test_non_positive_color_fails(self):
        for tube in self.level["tubes"]:
            tube["colors"] = [0 if color == 1 else color for color in tube["colors"]]
        with self.assertRaisesRegex(ValueError, "positive integers"):
            verify_catalog(self.catalog)

    def test_solution_length_must_match_metadata(self):
        self.level["minimum_pours"] = 4
        with self.assertRaisesRegex(ValueError, "must match stored solution length"):
            verify_catalog(self.catalog)

    def test_move_after_solved_fails(self):
        self.level["solution"].append({"from": 0, "to": 1})
        self.level["minimum_pours"] = 4
        with self.assertRaisesRegex(ValueError, "solution step 4 follows a solved board"):
            verify_catalog(self.catalog)

    def test_duplicate_id_fails(self):
        self.catalog["levels"].append(deepcopy(self.level))
        with self.assertRaisesRegex(ValueError, "Duplicate level ID"):
            verify_catalog(self.catalog)

    def test_permuted_tube_layout_fails(self):
        duplicate = deepcopy(self.level)
        duplicate["id"] = "v1-0002"
        duplicate["tubes"].reverse()
        self.catalog["levels"].append(duplicate)
        with self.assertRaisesRegex(ValueError, "duplicate layout under tube permutation"):
            verify_catalog(self.catalog)

    def test_color_renaming_audit_preserves_layout(self):
        first = canonical_with_color_relabeling([[1, 1, 2, 2], [2, 2, 1, 1], [], []], [1, 2])
        renamed = canonical_with_color_relabeling([[], [7, 7, 3, 3], [3, 3, 7, 7], []], [3, 7])
        different = canonical_with_color_relabeling([[1, 2, 1, 2], [2, 2, 1, 1], [], []], [1, 2])

        self.assertEqual(first, renamed)
        self.assertNotEqual(first, different)
