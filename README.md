# Hollowmere

Hollowmere is a BSc (Hons) Computer Science final-year project investigating constraint-based procedural narrative generation and world-state management in a playable detective game.

The project consists of two connected parts:

1. A deterministic narrative-generation and validation framework written in C#.
2. A single-player 3D detective game developed in Unity to demonstrate and evaluate the framework.

## Research focus

The framework aims to generate stories whose events, clues, characters, and locations remain consistent with narrative and world-state constraints. Planned evaluation includes seed-based experiments, fault injection, generator-variant comparisons, and validation with automated tests.

## Technology

- Engine: Unity [EXACT UNITY VERSION]
- Language: C#
- Render pipeline: Universal Render Pipeline (URP)
- Platform: Windows PC
- Version control: Git and Git LFS

## Current status

- [x] Unity project created
- [x] Git repository initialised
- [x] Initial project pushed to GitHub
- [ ] Initial greybox scene created
- [ ] Basic player movement and interaction
- [ ] Fixed hand-authored test mystery
- [ ] Procedural narrative model and generator
- [ ] Layered constraint validator
- [ ] Narrative runtime and world-state integration
- [ ] Automated benchmarks and evaluation

## Project structure

- `Assets/_Project/` — game code, scenes, data, art, audio, and prefabs
- `Assets/_Project/Scripts/Core/` — generation, narrative model, validation, and scoring
- `Assets/_Project/Scripts/Runtime/` — world state, player knowledge, and runtime narrative logic
- `Assets/_Project/Scripts/Game/` — Unity-facing gameplay, interaction, and UI code
- `Assets/Tests/` — EditMode and PlayMode tests
- `docs/` — project notes and development documentation
- `experiments/` — experiment configurations and generated results

## Opening the project

1. Install Unity `[EXACT UNITY VERSION]` through Unity Hub.
2. Clone this repository.
3. Open the repository root folder as a Unity project. Do not select only the `Assets` folder.
4. Allow Unity to import packages and generate `Library/`.
5. Open `Assets/_Project/Scenes/00_Greybox.unity`.
6. Press Play to run the current prototype.

## Development workflow

The `main` branch represents a working project state. Features are developed on short-lived branches, tested, and merged when complete. Unity `.meta` files are committed with their associated assets.

## Third-party assets

Third-party models, textures, audio, and other assets will be recorded with their source and licence information. Licences will be checked before assets are redistributed in this public repository or final build.

## Results and participant data

Raw experimental outputs and any approved, anonymised study data will be handled according to the project's ethics and data-management requirements. Identifiable participant information will not be committed to this repository.
