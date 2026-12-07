namespace _2048.Core;

public class GameBoard
{
    public const int Size = 4;
    public const int WinningTile = 2048;

    private readonly Random _random;
    private readonly int[,] _grid = new int[Size, Size];

    public GameState State { get; } = new();

    public GameBoard(int? seed = null)
    {
        _random = seed.HasValue ? new Random(seed.Value) : new Random();
        Reset();
    }

    public int GetTile(int row, int col)
    {
        ValidateIndex(row, col);
        return _grid[row, col];
    }

    public void Reset()
    {
        Array.Clear(_grid, 0, _grid.Length);
        State.ResetForNewGame();

        SpawnRandomTile();
        SpawnRandomTile();
    }

    public void ContinuePlaying()
    {
        if (State.Status == GameStatus.Won)
        {
            State.ContinueAfterWin = true;
            State.Status = GameStatus.Playing;
        }
    }

    public bool TryMove(MoveDirection direction)
    {
        if (State.Status == GameStatus.GameOver)
            return false;

        if (State.Status == GameStatus.Won && !State.ContinueAfterWin)
            return false;

        bool anyChanged = false;
        int movePoints = 0;
        bool reached2048ThisMove = false;

        for (int line = 0; line < Size; line++)
        {
            int[] originalLine = ExtractLine(line, direction);
            var (processedLine, lineChanged, linePoints, hitWin) = SlideAndMergeLine(originalLine);

            if (lineChanged)
            {
                WriteLine(line, direction, processedLine);
                anyChanged = true;
                movePoints += linePoints;
                if (hitWin)
                {
                    reached2048ThisMove = true;
                }
            }
        }

        if (!anyChanged)
            return false;

        State.AddScore(movePoints);
        SpawnRandomTile();

        if (reached2048ThisMove && !State.ContinueAfterWin)
        {
            State.Status = GameStatus.Won;
        }
        else if (!HasAvailableMoves())
        {
            State.Status = GameStatus.GameOver;
        }

        return true;
    }

    private (int[] Line, bool Changed, int PointsEarned, bool ReachedWin) SlideAndMergeLine(int[] line)
    {
        // 1. Compatta verso l'inizio dell'array (indice 0) rimuovendo gli zeri
        int[] compacted = new int[Size];
        int writeIndex = 0;
        bool changed = false;

        for (int i = 0; i < Size; i++)
        {
            if (line[i] != 0)
            {
                compacted[writeIndex] = line[i];
                if (writeIndex != i)
                {
                    changed = true;
                }
                writeIndex++;
            }
        }

        // 2. Fonde coppie adiacenti uguali (una sola fusione per tessera per turno)
        int pointsEarned = 0;
        bool reachedWin = false;

        for (int i = 0; i < Size - 1; i++)
        {
            if (compacted[i] != 0 && compacted[i] == compacted[i + 1])
            {
                int mergedValue = compacted[i] * 2;
                compacted[i] = mergedValue;
                compacted[i + 1] = 0;
                pointsEarned += mergedValue;
                changed = true;

                if (mergedValue >= WinningTile)
                {
                    reachedWin = true;
                }
            }
        }

        // 3. Ricompatta dopo le fusioni
        int[] finalLine = new int[Size];
        writeIndex = 0;
        for (int i = 0; i < Size; i++)
        {
            if (compacted[i] != 0)
            {
                finalLine[writeIndex++] = compacted[i];
            }
        }

        return (finalLine, changed, pointsEarned, reachedWin);
    }

    private int[] ExtractLine(int index, MoveDirection direction)
    {
        int[] line = new int[Size];

        for (int i = 0; i < Size; i++)
        {
            line[i] = direction switch
            {
                MoveDirection.Left => _grid[index, i],
                MoveDirection.Right => _grid[index, Size - 1 - i],
                MoveDirection.Up => _grid[i, index],
                MoveDirection.Down => _grid[Size - 1 - i, index],
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }

        return line;
    }

    private void WriteLine(int index, MoveDirection direction, int[] line)
    {
        for (int i = 0; i < Size; i++)
        {
            switch (direction)
            {
                case MoveDirection.Left:
                    _grid[index, i] = line[i];
                    break;
                case MoveDirection.Right:
                    _grid[index, Size - 1 - i] = line[i];
                    break;
                case MoveDirection.Up:
                    _grid[i, index] = line[i];
                    break;
                case MoveDirection.Down:
                    _grid[Size - 1 - i, index] = line[i];
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction));
            }
        }
    }

    private void SpawnRandomTile()
    {
        var emptyCells = new List<(int Row, int Col)>(Size * Size);

        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                if (_grid[r, c] == 0)
                {
                    emptyCells.Add((r, c));
                }
            }
        }

        if (emptyCells.Count == 0)
            return;

        var chosen = emptyCells[_random.Next(emptyCells.Count)];
        _grid[chosen.Row, chosen.Col] = _random.NextDouble() < 0.9 ? 2 : 4;
    }

    private bool HasAvailableMoves()
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                int current = _grid[r, c];
                if (current == 0)
                    return true;

                if (c + 1 < Size && _grid[r, c + 1] == current)
                    return true;

                if (r + 1 < Size && _grid[r + 1, c] == current)
                    return true;
            }
        }

        return false;
    }

    private static void ValidateIndex(int row, int col)
    {
        if (row < 0 || row >= Size || col < 0 || col >= Size)
        {
            throw new ArgumentOutOfRangeException(
                $"Coordinate fuori dalla griglia {Size}x{Size}: ({row}, {col}).");
        }
    }
}