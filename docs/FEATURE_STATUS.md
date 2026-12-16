# Feature status

Updated: 2026-12-17

| Area | Current state | What is still missing |
|---|---|---|
| WebXR Winter Lodge | Published prototype | Quest device verification and performance profiling |
| Hand locomotion | Prototype in browser scene | Physical Quest comfort/collision testing |
| Touch interaction | Local UI interaction | Robust input tests across controller/browser versions |
| Lobby computer | Local menu previews | Real server APIs and persistence |
| Game modes | Selectable menu previews | Maps, round state, objectives, matchmaking |
| Cosmetic Cabin | Local demo wallet and previews | Real inventory, equip replication and server currency |
| Winter Hunt | Five local collectibles and demo reward | Persistent/server-validated quests and rewards |
| Leaderboard | Honest empty state | Multiplayer identity and validated server data |
| Voice chat | Not implemented | Spatial voice service, controls and moderation |
| MyMoonke avatar | FBX and 3.05 MB GLB committed; WebXR scene references it | Quest visual verification and tracked-controller rig mapping |
| Unity build | Project files present | Unity compilation and Quest device testing |

## Verification notes

- GitHub Pages Actions success confirms the static WebXR site deployed.
- The avatar conversion workflow previously failed because FBX texture references pointed to an absolute Windows path that does not exist in CI. The conversion script now resolves texture basenames against the committed texture folder and packs only resolved images.
- No claim is made here that the current build has been tested in a headset.
