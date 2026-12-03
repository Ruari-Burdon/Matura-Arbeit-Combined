# Polytropos

A 2D pixel-art roguelike set in Greek mythology, made in Unity as part of my Maturaarbeit on how visual effects (VFX) influence player experience.

Kronos has risen again and his armies are invading the world. As the grandson of Odysseus, you fight your way up to Olympus. Every time you fall, the gods take pity on you and grant you a blessing, so you return stronger.

## About the project

The game was built to answer one question: **does the presence of visual effects change how players experience a game?** For the study, the same game was built in two versions:

- **Version 1:** with VFX (particles, hit stop, screen shake, trails, damage vignette and more)
- **Version 2:** without VFX, otherwise identical

40 participants played one of the two versions and then filled out a questionnaire made up of the **miniPXI** and the **GUESS-18**.

## Features

- Tutorial and 10 levels from the coast up to Olympus
- 28 blessings from 7 gods (Athena, Demeter, Hermes, Ares, Aphrodite, Hades, Poseidon), each with a legendary ability
- Permanent progress: blessings are kept after death
- Checkpoints at levels 1, 4 and 7
- Autosave when a level starts and when the game is closed
- One switch to turn all VFX on or off

## Technical details

- **Engine:** Unity 6.3 LTS (6000.3.9f1), Universal Render Pipeline (2D)
- **Packages:** Input System, Cinemachine, TextMeshPro
- **Language:** C#
- **Platforms:** Windows and Linux

The code is built around three design patterns:

- **Observer:** gameplay scripts announce events (hit, block, death, poison, …) and separate VFX and SFX scripts react to them, so effects can be removed without touching gameplay code.
- **State:** player life and movement, and enemy AI, are handled as states.
- **Strategy:** VFX on/off, directional and 360° blocking, enemy combat styles, projectile impacts and restart rules are interchangeable strategies.

All scripts are in `Assets/Scripts`.

## Opening the project

1. Install Unity 6.3 LTS (6000.3.9f1) via Unity Hub.
2. In Unity Hub, click **Add** and select this folder.
3. Open the **Cover Scene** and press Play.

Scene order in the build: Cover Scene, Tutorial, Level 1 to 10, Ending.

## Building the two study versions

In the **Cover Scene**:

- **Version 1 (VFX):** tick `vfxEnabled` on the VFXSettings object, and activate the menu video and `MenuBackground`.
- **Version 2 (no VFX):** untick `vfxEnabled`, deactivate the menu video and `MenuBackground`, and activate the static background image.

Save the scene before building. Windows builds use Direct3D 11. For Linux builds, the menu video must be transcoded to VP8.

## Credits and third-party assets

- Game design, programming and pixel art: Ruari Burdon
- Some backgrounds and cover art were created with the help of Google Gemini
- **Marcellus SC** font by Astigmatic, SIL Open Font License 1.1
- **Cinzel Decorative** font by Natanael Gama, SIL Open Font License 1.1
- **Aegeion** pixel font by NOW IN TIME ([itch.io](https://nowintime.itch.io/aegeion-pixel-font)), CC BY-NC-ND 4.0
- **LiberationSans** (TextMeshPro default font), SIL Open Font License 1.1
- Sound effects from [Epidemic Sound](https://www.epidemicsound.com), used under the author's subscription license. They may not be reused or redistributed from this repository.
- Music generated with [Mureka AI](https://www.mureka.ai), based on original melodies by Ruari Burdon

The licence texts of the fonts are included next to the font files.

## License

Copyright © 2026 Ruari Burdon. All rights reserved.

This repository is public as part of my Maturaarbeit. The code, art, story and other original content may not be copied, modified or distributed without my permission. Third-party assets remain under their own licenses (see above).
