# cs20200-20230272-flood-escape

An 8x8 elevation-based survival puzzle game written in F# for KAIST CS20200 (Spring 2026). Navigate the terrain and escape the rising tide!

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
  Verify with: `dotnet --version` (should show `10.x.x`)

### Run

You can run the game directly using the .NET CLI from the project directory.

```bash
dotnet run
```

### Build

```bash
dotnet build
```

---

## How to Play

### Board Layout

The game takes place on an 8x8 grid. The UI continuously displays your current elevation, the water level, and the elevation of your objectives at the top of the screen.

* `P` : Player's current position.
* `E` : The Exit (Destination).
* `K` : The Key (Appears only on Hard difficulty).
* `~` : Flooded cells (Impassable).
* `1-9` : Empty land, indicating the elevation of that specific cell.

### Taking a Turn

1. The game will prompt you to enter a difficulty level (`0` for Easy, `1` for Medium, `2` for Hard).
2. The current board and UI are printed.
3. You are prompted: `Enter move (w/a/s/d):`
   * `w` : Up
   * `a` : Left
   * `s` : Down
   * `d` : Right
4. **Movement Rules**: 
   * You can only move to an adjacent square if the elevation difference is **-1, 0, or +1**.
   * An elevation difference of **2 or more** is considered a steep **Cliff** and cannot be traversed.
   * Attempting an invalid move (into a cliff, out of bounds, or into a flooded cell) will not consume a turn; you will be asked to try again.

### Water Rise Mechanics

* The water level starts at **0**.
* For every **4 successful moves** you make, the water level increases by **1**.
* All cells with an elevation less than or equal to the current water level immediately turn into flooded zones (`~`) and become impassable.

### Winning & Ending

| Result | Condition |
| :--- | :--- |
| **Stage Clear!** (Win) | You successfully reach an unflooded Exit (`E`). *Note: On Hard difficulty, you must acquire the Key (`K`) first.* |
| **Drowned** (Lose) | The water level rises to equal or exceed the elevation of the cell you are currently standing on. |
| **Trapped** (Lose) | You have absolutely no valid moves left (surrounded by cliffs, boundaries, or water). |
| **Objective Lost** (Lose) | The Exit (`E`) or the unacquired Key (`K`) is swallowed by the rising water (`~`), making the game impossible to clear. |

---

## Example Session

```text
Select difficulty (0: Easy, 1: Medium, 2: Hard): 2
[Current P Elevation: 1] [Current Water Level: 0] [Elevation of E: 7] [Elevation of K: 5]

P 2 2 3 9 9 9 9 
9 4 3 3 9 9 9 9 
9 4 9 9 9 9 9 9 
9 4 9 9 9 9 9 9 
K 4 9 9 9 9 9 9 
9 5 5 5 6 9 9 9 
9 9 9 9 6 6 7 7 
9 9 9 9 9 9 9 E

Enter move (w/a/s/d): d
```

---

## Project Structure

```text
cs20200-20230272-flood-escape/
├── CLIFloodEscape.fsproj # .NET 10 F# project file defining compilation order
├── README.md             # Project documentation and requirements
├── Types.fs              # Domain models (Position, GameState, Difficulty, GameStatus)
├── MapData.fs            # Hardcoded 8x8 elevation maps and objective coordinates
├── GameLogic.fs          # Pure functions for move validation and state transitions
├── Display.fs            # Console rendering for the UI and grid map
└── Program.fs            # Main game loop, input handling, and entry point
```

### Key Types

```fsharp
type Position = { Row: int; Col: int }

type Difficulty = Easy | Medium | Hard

type MoveDirection = Up | Down | Left | Right

type GameStatus = Playing | Won | Drowned | Trapped | ObjectiveLost

type GameState = {
    PlayerPos: Position
    WaterLevel: int
    ValidMoveCount: int
    IsKeyAcquired: bool
    Difficulty: Difficulty
    Status: GameStatus
}
```

### Module Overview

| Module | Responsibility |
| :--- | :--- |
| `Types` | Domain models defining coordinates, difficulties, directions, and game statuses. |
| `MapData` | Hardcoded 8x8 elevation maps and objective positions for each difficulty level. |
| `GameLogic` | Pure functions for movement validation, boundary checks, cliff/flood detection, and game-over state transitions. |
| `Display` | Console rendering operations for the top status UI and the dynamic 8x8 grid map. |
| `Program` | Entry point; handles difficulty selection, reads user movement input, and drives the tail-recursive game loop. |

---

## Use of Large Language Models (LLM)

I utilized an LLM during the development of this project. My experience is documented below as per the project requirements:

* **What I used the LLM for**: 
    I used the LLM to translate and refine the initial project proposal, assist in debugging, fix syntax errors, and clean up the overall code formatting. It was also helpful in suggesting the functional paradigm structure (separating pure logic from side-effect I/O).
* **What I had to manually change or reprompt**: 
    The LLM caused F# type mismatch errors when formatting the dynamic Key UI string. I manually refactored Display.fs using a simple if-else branch to correctly toggle between [Elevation of K: X] and [Key: Acquired!].
* **The main point that the LLM was not able to do correctly**: 
    The LLM failed at level design and game balance. It generated flat, unplayable maps where the player drowned almost immediately. I had to manually design all the 8x8 grids myself to make the game actually playable, balanced, and fun.