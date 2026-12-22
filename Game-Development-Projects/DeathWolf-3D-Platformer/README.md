# DeathWolf — 3D Platformer

**Project type:** Level 2 Final Major Project (FMP) — Game Development  
**Engine:** Unity  
**Project duration:** Nine weeks  
**Status:** Coursework project completed. The recovered archive contains supporting evidence and selected scripts, but not a complete Unity project that can currently be opened and built.

## Overview

DeathWolf was a 3D platformer concept based on the *Deadpool & Wolverine* film theme. The project involved researching platform games, selecting a theme and target audience, planning level layouts, developing gameplay elements in Unity, producing promotional material and creating a website to present the game.

The final evaluation describes a working platform game with two playable levels. It also records a known issue with currency collection in Level 1. The project used a capsule as the player placeholder and obstacles in place of enemy characters so that development time could be focused on the game and level design.

## My contribution

The surviving coursework records the following activities:

- Researched platform games and considered mechanics such as running, jumping, sliding, combat, moving platforms and obstacles.
- Selected a 3D superhero-themed platformer concept.
- Planned level layouts and created map designs.
- Built level geometry in Unity using ProBuilder, based on layouts prepared during planning.
- Worked with gameplay scripts for moving platforms, respawning, spinning platforms and teleporting.
- Created menu and promotional artwork using graphic design tools.
- Recorded gameplay footage for a short trailer using OBS Studio.
- Built a supporting website using HTML and CSS.
- Completed weekly reflections and a final project evaluation.

## Gameplay systems evidenced in the recovered files

| System | Evidence | What it does |
|---|---|---|
| Moving platform | Code/MovingPlatform.cs and Code/WaypointPath.cs | Moves a platform between waypoint transforms and parents a player object while it is on the platform. |
| Respawn | Code/Respawn.cs | Returns the player to a respawn point when the player's Y position falls to or below a threshold. |
| Spinning platform | Code/SpinningPlatform.cs | Rotates a platform around its X axis. |
| Teleporter | Code/Teleport.cs | Moves the player to a destination when the player enters a trigger. |

These are recovered coursework scripts, not evidence of a complete, tested Unity build in this repository. They may require scene setup, component references, colliders, tags and further testing before use.

## Level planning

The archive contains level map images for Levels 1, 2 and 3, plus an earlier screenshot of a level layout. These show planning and iteration of platform routes and level structure.

The final evaluation specifically discusses the use of more challenging routes, moving platforms and respawn/teleporter behaviour. It also identifies possible future improvements such as checkpoints, power-ups, more obstacles, improved character assets and additional difficulty options.

## Research and design

The project archive includes research into:

- Platform games and their mechanics.
- Target audiences.
- Theme and visual direction.
- Audio and soundtrack ideas.
- Game trailer examples and promotional approaches.

The selected theme was a 3D platformer inspired by a superhero film. The research documents show how ideas from existing platform games informed the proposed movement, obstacles, platforms and level progression.

## Supporting deliverables

The recovered archive also contains:

- Level planning images and sketches.
- 3D model files and related game asset files.
- Game logo and poster artwork.
- Main menu background artwork.
- HTML and CSS files for the supporting website.
- A gameplay trailer video.
- Weekly reflections and a final evaluation.

The original Unity scenes and some other project files were removed before this archive was supplied, so the full game cannot be reconstructed from the available files alone.

## What I learned

This project helped me practise breaking a larger task into research, planning, production and evaluation stages. I gained experience working with Unity, level layout planning, basic C# gameplay scripts, asset preparation, website development and recording gameplay footage.

The project also highlighted areas I want to improve: writing more detailed development notes, learning Blender modelling and texturing, debugging gameplay systems independently, and expanding my C# knowledge.

## Evidence and limitations

This page describes only work supported by the recovered coursework archive and final evaluation. It does not claim that all assets or code were created from scratch, that the missing Unity project is currently buildable, or that the game was professionally released.

The project uses a film-inspired theme and references third-party intellectual property. It is presented here as an educational coursework project, not an official or commercial product.
