# GibbonVR WebXR prototype

This is an early browser-based prototype, separate from the Unity project.

## Run it
1. Publish this folder with GitHub Pages (repository Settings → Pages → GitHub Actions, after adding a Pages deployment workflow), or serve it from any HTTPS static host.
2. Open the published `webxr/index.html` URL in the Meta Quest browser.
3. Press **Enter VR** and allow the immersive session.

WebXR requires a supported browser and a secure HTTPS origin (localhost is the usual development exception).

## Controls
- Desktop: WASD to move; mouse to look.
- VR: headset to look; controller sticks for movement/turning where supported.

## Prototype status
This is a basic 3D jungle scene and VR entry test. It is **not yet** the full GibbonVR game: multiplayer, gorilla arm-swing locomotion, proper hand physics, grabbing, audio, progression, and Quest performance testing still need implementation and testing.
