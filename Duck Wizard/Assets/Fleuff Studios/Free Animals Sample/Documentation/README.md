# Free Animals Sample - Unity guide
by Fleuff Studios

A free sample of Fleuff Studios animals: 7 characters, 22 animations, side view, facing right. The full animal packs
are set up exactly the same way.

## Quick start
1. Open **Demo/Free Animals Sample Demo** and press Play to see every character.
2. Drag any prefab from **Prefabs/** into your scene. Each one has a SpriteRenderer and an Animator that plays idle.
3. Change animation from code: `GetComponent<Animator>().Play("walk");`

## What's inside
- **Sprites/<character>/** one horizontal strip per animation, already sliced.
- **Animations/<character>/** an Animation Clip per animation (fps and looping set) and an Animator Controller with one
  state per animation.
- **Prefabs/** a ready-made GameObject per character.
- No scripts are needed. The demo uses FleuffAnimationDemo (Shared) to cycle through the animations.

## Lining up
- The pivot is right under the feet, centred on the body: place the object on the ground.
- Characters face right. To face left, tick **Flip X** on the SpriteRenderer, or set `spriteRenderer.flipX = true`.

## Pixel-perfect tips
- Every sprite is imported at **16 pixels per unit** with **Point** filtering and **no compression**, so pixels stay sharp.
- Add **FleuffPixelCamera** (Fleuff Studios/Shared/Scripts) to an orthographic camera: it picks the biggest whole-number
  zoom that fits the screen, so every pixel stays the same size. Works with the Built-in Render Pipeline, URP and HDRP.

## Owning more than one Fleuff Studios pack
The shared scripts live in `Assets/Fleuff Studios/Shared/`. Every pack ships the same copy, so importing another pack
just updates it and never makes a duplicate.

## Support
Questions or requests: fleuffstudios.com (contact page). Credit is appreciated: "Art by Fleuff Studios".
