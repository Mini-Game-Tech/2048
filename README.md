# 2048 - Raylib-cs

A classic 2048 number puzzle game built with C# and Raylib-cs. Merge tiles to reach the 2048 tile and beyond!

## Overview

2048 is a single-player sliding block puzzle game. The object of the game is to slide numbered tiles on a grid to combine them and create a tile with the number 2048. The game features:

- Classic 4x4 grid (with options for 5x5)
- Two visual themes: Classic and Midnight
- Score tracking and best score persistence
- Smooth animations and responsive controls
- Game over and win conditions
- Keyboard and gamepad support

## Controls

| Action | Keyboard | Gamepad |
|--------|----------|---------|
| Move Left | Left Arrow, A | D-Pad Left / Left Stick Left |
| Move Right | Right Arrow, D | D-Pad Right / Right Stick Right |
| Move Up | Up Arrow, W | D-Pad Up / Up Stick Up |
| Move Down | Down Arrow, S | D-Pad Down / Down Stick Down |
| Restart | R key | RB / Right Trigger |
| Continue (after win) | C key / Enter | Y / Bottom Trigger |
| Back/Menu | ESC key | LB / Left Trigger |

## How to Play

1. Use arrow keys or WASD to move all tiles in the chosen direction
2. When two tiles with the same number touch, they merge into one tile with their combined value
3. Goal: Reach the 2048 tile (you can continue playing after winning!)
4. New tiles (2 or 4) appear after each move
5. Avoid getting stuck - game ends when no moves are possible

## Building and Running

### Prerequisites

- .NET 8.0 SDK or later
- Raylib-cs package (included in project references)

### Build & Run

```bash
dotnet run
```

Or build and run from your IDE.

## Project Structure

- `Program.cs` - Entry point, creates and runs the game controller
- `GameController.cs` - Main game loop, screen management, input handling
- `Core/GameBoard.cs` - Game logic, grid management, move validation
- `Core/GameState.cs` - State tracking (score, best score, game status)
- `Core/MoveDirection.cs` - Enum for move directions
- `Rendering/BoardRenderer.cs` - All visual rendering using Raylib-cs
- `Rendering/InputHandler.cs` - Input processing from keyboard/gamepad
- `Rendering/ThemePalette.cs` - Color theming (Classic and Midnight modes)
- `2048.csproj` - Project file with Raylib-cs dependency

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Security

Please see the [SECURITY](SECURITY.md) file for information about security practices and vulnerability reporting.

## Contributing

Please see the [CONTRIBUTING](CONTRIBUTING.md) file for guidelines on how to contribute to this project.