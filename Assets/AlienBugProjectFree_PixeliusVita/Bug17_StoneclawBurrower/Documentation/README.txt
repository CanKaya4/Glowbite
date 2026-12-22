Alien Bugs Free - Stoneclaw Burrower
Version 1.0.0  |  PixeliusVita  |  pixeliusvita@gmail.com

A free stylized fantasy creature from the Alien Bugs series. A hammer-headed digger with thick front claws, built to ram and pinch its way through dungeon floors.
Rigged, animated (idle + walk) and ready to drop into a URP project.

CONTENTS
AlienBugProjectFree_PixeliusVita/
  Bug17_StoneclawBurrower/
    Models/          Bug17.fbx (mesh, rig, 2 clips), Bug17_Mat.mat,
                     Bug17_Animator.controller, Bug17_BaseColor.png,
                     Bug17_Normal.png, Bug17_MetalRough.png
    Prefabs/         Bug17_StoneclawBurrower.prefab (Animator + CapsuleCollider)
    Demo/            Bug17_StoneclawBurrower_Demo.unity
    Documentation/   README.txt, AlienBugsFree_StoneclawBurrower_UserGuide.pdf
  PixeliusVita_Share/
                     Shaders, demo stage, demo scripts and UI sprites shared by every
                     Alien Bugs Free creature. Importing more free creatures merges
                     into this same folder.

QUICK START
1. Use a project with the Universal Render Pipeline (URP).
2. Open Bug17_StoneclawBurrower/Demo/Bug17_StoneclawBurrower_Demo.unity and press Play.
   Drag: orbit   Scroll: zoom   1 / 2 or the buttons: Idle / Walk   O: auto orbit
3. Drag Prefabs/Bug17_StoneclawBurrower.prefab into your scene.
   The Animator Controller starts in idle. Set the bool parameter "Walking" to true
   for walk_normal and back to false for idle (0.15 s blend):
       GetComponent<Animator>().SetBool("Walking", true);

SPECS
- 5,472 triangles, 2,747 vertices
- Generic rig, 30 deform bones, up to 4 weights per vertex
- Animations (30 fps, in place, seamless loops):
    idle          2.00 s
    walk_normal   0.47 s
- Walk ground speed: about 0.78 m/s at normal playback. Move the creature at this
  speed while walk_normal plays and the feet stay planted.
- Textures (PNG, 2048 x 2048): Base Color, Normal, Mask (R = AO, G = Roughness,
  B = Metallic)
- Material: Bug17_Mat on PixeliusVita/AlienBugFreeOmniCozyMobile

SHADER  (PixeliusVita/AlienBugFreeOmniCozyMobile)
- Optional normal and mask maps, PBR specular and reflections
- Outline, rim light, stylized clay lighting, tint
- Hit flash: _HitFlash (0 - 1) and _HitFlashColor. Use a MaterialPropertyBlock to
  flash one creature without touching the shared material.
- Dissolve: tick "Enable Dissolve" on the material, then drive _DissolveAmount (0 - 1).
- Works with Forward and Forward+, receives and casts shadows, fog.

COMPATIBILITY
- Unity 2022.3.62f3 or newer (built in Unity 6)
- Universal Render Pipeline (URP) only
- Demo scene works with both the Input Manager and the Input System

WANT THE FULL CREATURE?
The Stoneclaw Burrower comes from Alien Bugs Vol.1 (20 creatures). In Alien Bugs Vol.1 it has
16 animations (2 idles, walk slow / normal, run, sprint, 90 degree turns, 4 attacks, hit, stun, 2 deaths),
combat skills with VFX and a playable skill arena.
Search "Alien Bugs Vol.1" by PixeliusVita on the Unity Asset Store.

THIRD-PARTY
No third-party assets are included. The demo UI uses Unity's built-in font.

SUPPORT
pixeliusvita@gmail.com
