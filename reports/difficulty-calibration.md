# Difficulty calibration

The first ten puzzles use two colors and introduce the minimum-pour targets in the order 3, 3, 4, 4, 5, 5, 5, 6, 6, 6. Start the onboarding observation with `v1-0001`, then observe independent solving from `v1-0002`. The three-color band starts at `v1-0011` and the four-color band at `v1-0041`. Use both transitions in a second observation session to check the effect of introducing another color. The [audit output](content-validation.txt) records the complete distributions and catalog fingerprint.

Run `python3 tools/levels.py --audit` to repeat the machine check. The C# test run independently found the shortest path length for each of the 100 opening boards and replayed all 100 stored paths. [C# test results](content-logic.txt)

The color-renaming audit identified `v1-0008` with `v1-0009` and `v1-0022` with `v1-0026` as equivalent. The current catalog retains both pairs and their stable IDs. Ask players whether those puzzles feel repetitive and record the result before deciding on future featured sequences.

For each observed level, record the level ID, time to first legal pour, completion time, pours, undos, restarts, hint requests, and where a player stops or seeks help. Record the initial 30-second first-pour goal and the first five-minute restoration goal separately. Compare unaided completion and friction within each color band and at the two transition levels. Player difficulty calibration awaits an observed session with a playable build.
