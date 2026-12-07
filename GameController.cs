using Raylib_cs;
using _2048.Core;
using _2048.Rendering;

namespace _2048;

public class GameController
{
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly string _title;

    private readonly GameSettings _settings;
    private readonly InputHandler _inputHandler;
    private readonly BoardRenderer _renderer;

    private GameBoard _board;
    private ScreenMode _currentScreen = ScreenMode.MainMenu;
    private bool _shouldExit;

    public GameController(
        int screenWidth = 540,
        int screenHeight = 680,
        string title = "2048 - Raylib-cs")
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _title = title;

        _settings = new GameSettings();
        _inputHandler = new InputHandler();
        _renderer = new BoardRenderer();
        _board = new GameBoard(_settings.GridSize);
    }

    public void Run()
    {
        Raylib.InitWindow(_screenWidth, _screenHeight, _title);
        Raylib.SetTargetFPS(60);

        try
        {
            while (!Raylib.WindowShouldClose() && !_shouldExit)
            {
                Update();
                Render();
            }
        }
        finally
        {
            Raylib.CloseWindow();
        }
    }

    private void Update()
    {
        if (_currentScreen == ScreenMode.Playing)
        {
            if (_inputHandler.IsRestartPressed())
            {
                _board.Reset();
                return;
            }

            if (_board.State.Status == GameStatus.Won && _inputHandler.IsContinuePressed())
            {
                _board.ContinuePlaying();
                return;
            }

            MoveDirection? direction = _inputHandler.PollMoveDirection();
            if (direction.HasValue)
            {
                _board.TryMove(direction.Value);
            }
        }
        else if (_currentScreen is ScreenMode.HowToPlay or ScreenMode.Options)
        {
            if (_inputHandler.IsBackPressed())
            {
                _currentScreen = ScreenMode.MainMenu;
            }
        }
    }

    private void Render()
    {
        int currentWidth = Raylib.GetScreenWidth();
        int currentHeight = Raylib.GetScreenHeight();

        Raylib.BeginDrawing();
        try
        {
            switch (_currentScreen)
            {
                case ScreenMode.MainMenu:
                    _renderer.DrawMainMenu(
                        currentWidth,
                        currentHeight,
                        _settings,
                        _board.State.BestScore,
                        out ScreenMode? nextScreen,
                        out bool requestExit
                    );
                    if (requestExit) _shouldExit = true;
                    if (nextScreen.HasValue)
                    {
                        if (nextScreen.Value == ScreenMode.Playing)
                        {
                            RebuildBoardPreservingBestScore();
                        }
                        _currentScreen = nextScreen.Value;
                    }
                    break;

                case ScreenMode.HowToPlay:
                    _renderer.DrawHowToPlay(currentWidth, currentHeight, _settings, out bool backFromHelp);
                    if (backFromHelp) _currentScreen = ScreenMode.MainMenu;
                    break;

                case ScreenMode.Options:
                    _renderer.DrawOptions(
                        currentWidth,
                        currentHeight,
                        _settings,
                        out bool settingsChanged,
                        out bool backFromOptions
                    );
                    if (settingsChanged)
                    {
                        RebuildBoardPreservingBestScore();
                    }
                    if (backFromOptions) _currentScreen = ScreenMode.MainMenu;
                    break;

                case ScreenMode.Playing:
                    _renderer.DrawGame(
                        _board,
                        _settings,
                        currentWidth,
                        currentHeight,
                        out bool requestMainMenu,
                        out bool requestRestart,
                        out bool requestContinue,
                        out bool requestExitGame
                    );
                    if (requestMainMenu) _currentScreen = ScreenMode.MainMenu;
                    if (requestRestart) _board.Reset();
                    if (requestContinue) _board.ContinuePlaying();
                    if (requestExitGame) _shouldExit = true;
                    break;
            }
        }
        finally
        {
            Raylib.EndDrawing();
        }
    }

    private void RebuildBoardPreservingBestScore()
    {
        int previousBest = _board.State.BestScore;
        _board = new GameBoard(_settings.GridSize);
        _board.State.BestScore = previousBest;
    }
}