# Dungeon of the Mad Wizard — 3D Action RPG

A 3D Unity action role-playing game set in a simple sword-and-sorcery world. Players control a character that must escape a dungeon by progressing upwards to the exit. 

---

## Features

* **Replay-ability**
  * Score mechanic gives the player a rating (A, B, C, D, F) upon completion, encouraging replays.
  * Secret areas encourage exploration.
* **Adaptive Difficulty**
  * Difficulty is slightly reduced upon game over by giving the player a boost to max health upon restart, which stacks.
* **Final Project Score**
  * The only project in class to get 100/100, a perfect score (by class standards anyway). 

---

## Architecture & Key Scripts

| Script / Asset | Role |
| :--- | :--- |
| `PlayerCombat.cs` | Manages the basic attack (left mouse click) of the player. Tracks the cooldown and all enemies in attack range. |
| `AOEAttack.cs` | Manages the special attack (right mouse click) of the player. Tracks the cooldown, all enemies in attack range and mana cost. |
| `ScoreManager.cs` | Keeps track of the player's score. Defeating enemies and finding treasure increases it. Also displays the rating based on score on game completion. |
| `DungeonEnemy.cs` | Blueprint for every enemy in the game. Manages combat and movement based on player proximity. Also includes a backup death animation (shrink with particle effect). |

---

## Prerequisites & Setup

### 1. Playing the game
1. Game is available to play for free at https://r3nz0kuk3n.itch.io/dungeon-of-the-mad-wizard
