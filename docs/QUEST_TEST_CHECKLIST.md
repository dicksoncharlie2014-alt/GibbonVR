# Meta Quest smoke-test checklist

Run this checklist on the published build after each significant WebXR update. A green deployment or static validator is not a substitute for a real headset test.

## Before entering VR

- [ ] Open https://dicksoncharlie2014-alt.github.io/GibbonVR/ in Meta Quest Browser.
- [ ] Confirm the page finishes loading without a blank scene or missing-asset error.
- [ ] Confirm the welcome panel and Enter VR button are readable.
- [ ] Confirm the GLB avatar loads, has the expected scale/orientation, and is not floating or buried.

## In the lodge

- [ ] Enter immersive VR and confirm the view starts at a comfortable height.
- [ ] Move with the thumbstick; check speed and direction.
- [ ] Move with each controller independently; check hand-swing locomotion.
- [ ] Confirm locomotion does not require crouching or reaching the floor.
- [ ] Check the room boundary, walls, floor and furniture for clipping.
- [ ] Touch the computer, leaderboard and shop displays; verify there are no visible laser beams.
- [ ] Open Field Guide, Player Settings and Session Stats.
- [ ] Change movement speed, close the menu, and verify the setting survives a page reload.
- [ ] Find all five glowing Winter Hunt crystals and verify the reward appears once.
- [ ] Open each cosmetic display and check that menu text is readable at headset distance.

## Comfort and performance

- [ ] Test for at least ten minutes; note frame drops, overheating, memory warnings and browser reloads.
- [ ] Check that snow and lights do not cause noticeable stutter.
- [ ] Confirm UI panels do not block the view or trap the user.
- [ ] Test exit/re-enter VR and a full browser refresh.
- [ ] Record headset model, browser version, date and any reproducible issues.

## Report results

Write down pass/fail for each section and include screenshots or a short recording for visual defects. Do not mark multiplayer, voice chat, saved inventory or game modes as tested until those services actually exist.
