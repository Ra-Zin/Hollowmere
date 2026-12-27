# Hollowmere

> A procedural narrative-driven 3D detective game set in a mysterious, fog-bound fishing village.

## About the Project

**Hollowmere** is a single-player 3D detective game that explores the use of procedural narrative generation and constraint-based systems to create coherent, replayable mystery experiences.

Set in an isolated fishing village surrounded by dense fog, players take on the role of an investigator tasked with uncovering the truth behind a series of mysterious killings.

Unlike traditional detective games that follow a fixed storyline, Hollowmere aims to generate different mystery scenarios using predefined characters, events, clues, locations, and narrative constraints.

Each generated scenario is intended to maintain logical consistency, meaningful cause-and-effect relationships, and a completable investigation.

## Project Objectives

The main objective is to design and develop a constraint-based procedural narrative system capable of generating coherent and playable detective stories.

The project aims to:

- Develop a procedural narrative generation system using predefined story elements and constraints.
- Maintain a consistent world state throughout the investigation.
- Ensure logical relationships between characters, events, clues, and locations.
- Validate generated stories before they are presented to the player.
- Provide replayability through different generated mystery scenarios.
- Evaluate the reliability and effectiveness of the procedural generation system.

## Gameplay Overview

Hollowmere combines detective investigation, exploration, survival, and mystery-solving mechanics.

The investigation takes place over three days and nights.

### Daytime — Investigation

During the day, players can:

- Explore different locations within the village.
- Investigate crime scenes and discover clues.
- Question villagers and suspects.
- Examine objects and gather evidence.
- Connect information to uncover inconsistencies.

### Nighttime — Survival

At night, the village becomes more dangerous.

Players must:

- Avoid threats lurking in the darkness.
- Use the environment to hide and survive.
- Protect themselves while continuing the investigation.
- Prepare for the next stage of the mystery.

### Final Night — The Accusation

On the final night, players must use the evidence they have collected to identify the culprit.

The outcome will depend on the investigation and the evidence available to support the accusation.

## Core Technical Systems

The project focuses on developing several interconnected systems.

| System | Responsibility |
|---|---|
| Procedural Story Generator | Generates mystery scenarios using predefined elements and constraints. |
| Story Validator | Checks the logical consistency and playability of generated stories. |
| World State Manager | Maintains the current state of the game world. |
| Narrative Runtime | Controls story progression and narrative events during gameplay. |
| Investigation System | Handles clues, evidence, interactions, and discoveries. |
| AI System | Controls the behaviour of threats and other characters. |

## Procedural Narrative Generation

The central technical component of Hollowmere is its procedural narrative generation system.

The system aims to generate stories using:

- Characters and their relationships.
- Events and their causal dependencies.
- Clues and their connections to events.
- Locations and accessibility conditions.
- Narrative constraints and validation rules.

A seed-based generation approach will allow the system to produce different scenarios while maintaining reproducibility.

Generated stories will be validated to check whether their required events, clues, investigation paths, and endings are logically consistent and achievable.

## Technology Stack

| Technology | Purpose |
|---|---|
| Unity 6 | Game engine |
| C# | Game logic and system development |
| Universal Render Pipeline (URP) | 3D rendering |
| Unity Test Framework | Automated testing |
| Git | Version control |
| GitHub | Source code management |

## Project Structure

The project follows a modular structure using Unity Assembly Definitions.

```text
Assets/
  _Project/
    Art/
      Materials/
      Models/
      Textures/
    Audio/
    Prefabs/
    Scenes/
      00_Greybox.unity
    Data/
      Characters/
      Locations/
      Clues/
      StoryRules/
      Dialogue/
    Scripts/
      Core/
        Model/
        Generation/
        Validation/
        Scoring/
      Content/
      Runtime/
        WorldState/
        Knowledge/
        Quests/
        Dialogue/
        Persistence/
      Game/
        Player/
        Interaction/
        UI/
        NPC/
        SceneBinding/
  Tests/
    EditMode/
    PlayMode/
Packages/
ProjectSettings/
docs/
experiments/
  configs/
  results/
tools/
```

*The structure represents the planned organization and may evolve during development.*

## Testing and Evaluation

Testing will be an important part of the project, particularly because generated stories must be more than just different: they must also be logically consistent and playable.

Planned testing activities include:

- Testing story generation across different random seeds.
- Checking causal relationships between generated events.
- Verifying clue availability and accessibility.
- Testing whether required investigation objectives can be completed.
- Checking whether generated stories have reachable endings.
- Evaluating generation reliability across multiple scenarios.

Unity's Test Framework will be used to develop automated tests for individual systems.

## Project Information

**Project Name:** Hollowmere

**Project Type:** Single-player 3D Detective / Mystery Game

**Engine:** Unity 6.7

**Programming Language:** C#

**Project Category:** Final Year Project (FYP)

---

*Hollowmere aims to explore how procedural generation and constraint-based validation can be combined to create coherent, replayable interactive mystery experiences.*
