# GibbonVR Roadmap

This roadmap separates prototype UI from real systems. Items are not complete merely because a menu button exists.

## Current foundation

- [x] WebXR Winter Lodge scene published through GitHub Pages.
- [x] Arm-swing locomotion prototype with thumbstick fallback.
- [x] Hand-touch interaction with no visible laser beams.
- [x] Walk-in cosmetic cabin and lobby computer UI.
- [x] Empty leaderboard state (no fabricated players).
- [x] Field Guide, local movement-speed setting and session statistics.
- [x] Five-object Winter Hunt with a local demo reward.
- [x] Convert uploaded MyMoonke FBX to GLB and package the repository textures.\n- [ ] Verify avatar materials, proportions and appearance on a physical Quest.
- [ ] Map tracked hand/controller poses to the avatar rig.
- [ ] Verify all interactions and comfort on a physical Meta Quest.

## Priority 1 — reliable player foundation

- [ ] Confirm avatar rig hierarchy, scale, origin, bind pose and hand attachment points.
- [ ] Replace placeholder hands/arms with the correct rigged player mesh.
- [ ] Add configurable locomotion comfort options and a seated/limited-space fallback.
- [ ] Add collision boundaries and prevent players moving through lodge walls.
- [ ] Profile frame time, memory and draw calls on Quest hardware.

## Priority 2 — real social multiplayer

- [ ] Select and document a maintained networking stack and hosting plan.
- [ ] Implement authenticated player identity and server-authoritative room membership.
- [ ] Add public room discovery, private room codes, party invites and reconnect handling.
- [ ] Synchronise player transforms, hand poses, cosmetics and room state.
- [ ] Add spatial voice chat, mute/block/report flows and privacy controls.
- [ ] Populate the leaderboard only from validated server data.

## Priority 3 — complete original game modes

- [ ] Regular social mode with a stable lobby-to-round flow.
- [ ] Mines exploration map with collectible resources and return objectives.
- [ ] Original school-horror mode with readable objectives and fair monster AI.
- [ ] Be the Monster mode with voting, round timer, sonar rules and spectator flow.
- [ ] Don't Splash mode with safe routes, changing hazards and round progression.
- [ ] Sandbox mode with safe building toys and host moderation.

## Priority 4 — progression and cosmetics

- [ ] Player profiles, server-backed XP and level progression.
- [ ] Daily/weekly quests with server-side validation and reset schedule.
- [ ] Cosmetic inventory, equip slots, unlock conditions and persistence.
- [ ] Walk-in shop backed by server catalogue; no real-money purchase flow until platform requirements are met.
- [ ] Player colour and cosmetic replication to other clients.

## Priority 5 — release quality

- [ ] Accessibility review: comfort, colour contrast, readable text and remappable controls.
- [ ] Performance budget and low-end Quest fallback.
- [ ] Automated web checks plus a repeatable Quest test checklist.
- [ ] Privacy, safety, reporting, moderation and age-appropriate design review.
- [ ] Store assets, permissions, privacy policy and Meta submission checklist.

## Release rule

Do not describe a feature as live until its backend or runtime behaviour exists and it has been tested. A green GitHub Pages deployment is a website deployment result, not proof of Unity compilation, multiplayer operation or Quest compatibility.
