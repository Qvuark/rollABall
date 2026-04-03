# Roll-a-Ball 3D

A 3D mini-game based on the Unity Learn Roll-a-Ball tutorial, extended with additional mechanics and features.

## Description

The player controls a ball and collects pickups on the arena while avoiding an enemy.
Collect 12 pickups to win. If the enemy touches the player — game over.

## Core Tutorial Features

- Player movement via Unity Input System
- Physics-based movement using Rigidbody and AddForce
- Pickup collection via OnTriggerEnter
- Camera following the player
- UI pickup counter

## Environment Improvements

- Expanded arena with obstacles and walls
- Custom materials and colors
- Background music
- Particle effects on pickup collection
- Sound effects on pickup collection

## Menus

- Main menu with Play, Settings and Exit buttons
- End game screen showing Win/Lose result with Retry and Exit to Menu buttons

## Settings

- Music volume slider
- Difficulty selection (Easy / Medium / Hard) — adjusts enemy movement speed
- Enemy count slider (1–5 enemies)

## Additional Mechanics

### 1. Speed Boost
A collectible pickup that temporarily doubles the player's movement speed for 5 seconds.
Spawns randomly on the arena alongside the invisibility potion.

### 2. Invisibility Potion
A collectible pickup that makes the player invisible to enemies for 5 seconds.
While active, enemies stop chasing the player and collision with them is ignored.

### 3. Random Collectible Spawning
Pickups do not all appear at once. Only one collectible is visible at a time —
the next one appears at a random position only after the current one is collected.
Power-ups (speed boost and invisibility) also spawn randomly at set intervals.

### 4. Difficulty and Enemy Count Settings
Players can adjust the game difficulty before starting:
- **Easy** — enemies move slowly
- **Medium** — enemies move at normal speed
- **Hard** — enemies move fast

The number of active enemies can be set from 1 to 5.
All settings are saved between sessions via PlayerPrefs.

## Controls

- **WASD / Arrow Keys** — move the ball