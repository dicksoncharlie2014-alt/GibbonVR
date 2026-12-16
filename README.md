# GibbonVR

GibbonVR is an original social VR prototype for Meta Quest and compatible WebXR browsers. The current public build is a playable **single-user lobby prototype**, not a finished multiplayer game.

## Play the current WebXR build

https://dicksoncharlie2014-alt.github.io/GibbonVR/

Open the link in the Meta Quest Browser and select **Enter VR**. Desktop fallback: WASD + mouse.

## What is in the current prototype

- Winter Lodge hub with timber cabin architecture, fireplace, lanterns, snowfall and lounge details.
- Hand-swing locomotion with a thumbstick fallback. Movement is designed not to require floor touching.
- Touch-style hand interaction on the room terminal, leaderboard and cosmetic displays; no visible laser pointers.
- Lobby computer with selectable mode previews, party UI, fur-colour preview, daily quest copy and progression preview.
- Walk-in Cosmetic Cabin with cosmetic display interactions and a local demo wallet.
- Five-crystal Winter Hunt around the lodge, with a local demo-coin reward.
- Field Guide, adjustable local movement speed and session-only movement/time statistics.
- Empty leaderboard state rather than fabricated player names.

## Important limitations

The following are **not implemented as live online services**: multiplayer rooms, party invites, matchmaking, voice chat, player accounts, cross-device cosmetics/inventory, server currency, saved XP/quests, moderation/reporting, and real leaderboard data. Game modes are menu previews, not complete rounds or maps. Local demo coins and purchases have no real value.

The uploaded MyMoonke FBX is in the Unity project and has now been converted to a 3.05 MB GLB committed at `webxr/assets/mymoonke.glb`. The WebXR scene references that model and reports load success/failure in its status line. The WebXR avatar rig is not yet mapped to tracked controller animation, and its appearance still needs a physical Quest check.

The Unity project and Quest runtime have not been compiled or device-tested by this repository workflow. A successful Pages deployment only confirms that the website was published.

## Project layout

- `Assets/GibbonVR/` — Unity assets and C# scripts.
- `Packages/` and `ProjectSettings/` — Unity project configuration.
- `webxr/` — browser/Quest WebXR prototype.
- `.github/workflows/` — import, conversion and Pages deployment automation.
- `tools/convert_mymoonke.py` — FBX-to-GLB conversion script.

## Development principles

- Keep the game original; use other games only as high-level genre inspiration.
- Never fake online players, server state or completed features.
- Prefer Quest-friendly geometry, restrained lights and efficient draw calls.
- Preserve third-party licence notices and only use assets with appropriate rights.
- Test changes in a desktop browser and on an actual Quest before calling them verified.

See [ROADMAP.md](ROADMAP.md) and [docs/FEATURE_STATUS.md](docs/FEATURE_STATUS.md) for the development plan and honest feature status.
