# UI and accessibility

The game uses a 720 × 1280 portrait stage fitted inside Unity's reported safe area. The underwater background fills the display. The puzzle shows its level or Daily date, coins, tube grid and undo, restart and hint controls, with entries for Levels, Daily and Reef. Restart confirmation preserves the wallet. Completion exposes next or replay for story and return to story from Daily.

Levels shows unlock and completion state. Daily shows available UTC dates and play, resume or replay state. The reef screen browses zones, picks sites and moves items between a site and the owned collection. The shop shows virtual costs and unlock thresholds. Milestones show targets and earned rewards. Settings links to help, privacy, credits and local diagnostics.

Settings persist sound effects, ambient music, completion haptics, reduced motion, liquid numbers and larger text. Liquid numbers distinguish colors without hue. Larger text uses a 1.2× setting. English is the fallback for keyed localization resources. Review translations and translated layouts before adding locales. The touch target goal is 44 pt on iOS and 48 dp on Android. Verify physical sizing, contrast, readable text and unclipped navigation on small, tall, notched and tablet displays.

Selection lift takes 120 ms. The pour travels and tilts, clips liquid to each tube and connects the source to the receiving liquid with a stream. Transfer duration depends on amount. A completed board animates a glow, and screens fade on entry. Reduced motion bypasses motion. Controls are unavailable during a committed transfer. Pause snaps to the saved board. Validate interaction, audio and vibration on devices as part of release acceptance.
