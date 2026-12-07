using Raylib_cs;
using _2048.Core;

namespace _2048.Rendering;

public class InputHandler
{
    public MoveDirection? PollMoveDirection()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
            return MoveDirection.Left;

        if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
            return MoveDirection.Right;

        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
            return MoveDirection.Up;

        if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
            return MoveDirection.Down;

        return null;
    }

    public bool IsRestartPressed() =>
        Raylib.IsKeyPressed(KeyboardKey.R);

    public bool IsContinuePressed() =>
        Raylib.IsKeyPressed(KeyboardKey.C) || Raylib.IsKeyPressed(KeyboardKey.Enter);

    public bool IsBackPressed() =>
        Raylib.IsKeyPressed(KeyboardKey.Escape);
}