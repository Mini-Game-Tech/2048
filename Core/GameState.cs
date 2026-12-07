namespace _2048.Core;

public enum ScreenMode
{
    MainMenu,
    Playing,
    HowToPlay,
    Options
}

public enum GameStatus
{
    Playing,
    Won,
    GameOver
}

public enum ColorThemeMode
{
    Classic,
    Midnight
}

public class GameSettings
{
    public int GridSize { get; set; } = 4;
    public ColorThemeMode ThemeMode { get; set; } = ColorThemeMode.Classic;
    public bool ShowControlsHint { get; set; } = true;
}

public class GameState
{
    public int Score { get; set; }
    public int BestScore { get; set; }
    public GameStatus Status { get; set; } = GameStatus.Playing;
    public bool ContinueAfterWin { get; set; }

    public void AddScore(int points)
    {
        if (points <= 0) return;

        Score += points;
        if (Score > BestScore)
        {
            BestScore = Score;
        }
    }

    public void ResetForNewGame()
    {
        Score = 0;
        Status = GameStatus.Playing;
        ContinueAfterWin = false;
    }
}