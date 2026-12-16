# GibbonVR Development Roadmap

GibbonVR takes inspiration from the social flow and gameplay variety of successful arm-locomotion VR games, while keeping its own school setting, original characters, maps, creatures, names and visual identity. This is a feature plan, not a claim that online services are already working.

## 1. VR foundations
- Meta Quest 3 support with tracked head and hands.
- Comfortable arm-powered locomotion, climbing, pushing and grabbing.
- Original three-digit hands and legless gibbon avatar.
- Options for comfort, turning, audio and accessibility.

## 2. Social hub and parties
- Detailed walkable school hub with a physical computer, leaderboard, noticeboards and cosmetic cabin.
- Public room browser and private room codes.
- Parties so friends can group up and stay together between rounds.
- Player profiles, levels, mute and report controls.
- Fur colour selection at the hub computer.
- Live voice chat and room population once networking and moderation are integrated.

## 3. Progression
- Daily and rotating challenges for exploration, teamwork and game rounds.
- XP, player levels, titles and cosmetic unlocks.
- Persistent inventory, earned currency and saved outfits.
- Leaderboards based on real server data, with clear anti-cheat and moderation rules.

## 4. Original school world
- Classrooms, corridors, cafeteria, gym, library, reception and playground.
- Secret routes, vents, climbing areas and interactive objects.
- Distinct themed locations with readable navigation and environmental storytelling.
- Original sound, lighting, props and environmental effects.

## 5. Game modes and gameplay loops
- **Regular / Just Chilling:** social exploration and casual play.
- **Mines:** explore original underground areas, collect resources and return safely to a school-world processing point.
- **Monsters in the School:** explore, complete objectives and avoid original creatures.
- **Be the Monster:** one player takes the creature role in short rounds; use fair tracking and clear counterplay.
- **Sandbox:** experiment with physics, climbing and approved toys.
- **Don’t Splash:** navigate a rising-water obstacle course with moving platforms and hazards.
- Each mode needs its own map flow, objectives, round start/end, scoring and replay loop.

## 6. Cosmetics
- Walk-in shop with physical shelves, display stands, try-on preview and checkout point.
- Hats, masks, glasses, backpacks, trails, fur patterns and original creature cosmetics.
- Preview before purchase; earned currency and saved inventory.
- No real-money purchases until platform requirements, parental safeguards and secure purchase handling are designed.

## 7. Online services and safety
- Room hosting, matchmaking, private invites and synchronised player avatars.
- Server-authoritative progression and inventory.
- Voice controls, mute/block/report, moderation workflow and privacy-conscious defaults.
- Protect younger players and provide safe social defaults.

## 8. Testing and release
- Test locomotion comfort, collision, tracking and multiplayer latency.
- Optimise models, materials, lighting and effects for standalone Quest performance.
- Test every mode and social flow on real Quest hardware.
- Keep the WebXR page as a browser prototype; the complete Quest game requires a working Unity build and integrated services.

## Asset and originality rule
All game assets must be original or properly licensed. GILLA is a source of high-level inspiration only; do not copy its branding, maps, characters, artwork, UI assets or proprietary content.


## 9. Current WebXR visual polish pass
- Main hub target: a dark winter-night cabin with warm lanterns, a visible fireplace glow, timber trim, readable window framing, snowy pine silhouettes, layered rugs, soft seating and a warm chandelier.
- Keep the lobby readable and navigable: preserve clear walking space between the spawn point, room computer, leaderboard, and cosmetic cabin.
- Art direction: use clean silhouettes, consistent material roughness, restrained warm/cool contrast and fewer oversized flat-colour surfaces. Prefer authored low-poly meshes with bevels and proper UV textures over piles of primitive boxes for the final Quest build.
- Performance: keep lighting and particle counts conservative for standalone Quest; profile on headset before increasing shadows, transparency or post-processing.
- Inspiration guardrail: borrow only broad design principles from Gorilla Tag, GILLA and MonkRot (expressive arm locomotion, social hubs, readable game loops and playful cosmetics). All GibbonVR maps, UI styling, characters, sounds and props remain original or properly licensed.

## 10. Current prototype truth
- The WebXR page is an interactive visual prototype, not the finished Quest game.
- Party invites, public/private matchmaking, live voice, server-backed leaderboard, XP, quests, currency, inventory and purchases are not yet connected to online services.
- WebXR arm-swing and thumbstick movement are experimental and must be comfort-tested on Quest.
- The Unity project and GorillaLocomotion integration still require a real Unity build, device testing, profiling and store-readiness work.
