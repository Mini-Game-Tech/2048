using System.Numerics;
using Raylib_cs;
using _2048.Core;

namespace _2048.Rendering;

public enum ButtonRole
{
    Primary,
    Secondary,
    Danger
}

public class BoardRenderer
{
    private const int Padding = 20;
    private const int HeaderHeight = 112;
    private const int GridGap = 10;
    private const float CornerRoundness = 0.14f;
    private const int RoundSegments = 10;

    public bool DrawMainMenu(
        int screenWidth,
        int screenHeight,
        GameSettings settings,
        int bestScore,
        out ScreenMode? nextScreen,
        out bool requestExit)
    {
        nextScreen = null;
        requestExit = false;

        var palette = ThemePalette.GetPalette(settings.ThemeMode);
        Raylib.ClearBackground(palette.Background);

        Vector2 mousePos = Raylib.GetMousePosition();
        bool clicked = Raylib.IsMouseButtonReleased(MouseButton.Left);

        int centerX = screenWidth / 2;
        int cardWidth = Math.Min(440, screenWidth - Padding * 2);
        int cardHeight = Math.Min(540, screenHeight - Padding * 2);
        int cardX = centerX - cardWidth / 2;
        int cardY = (screenHeight - cardHeight) / 2;

        // Ombra e card centrale
        Raylib.DrawRectangleRounded(
            new Rectangle(cardX + 4, cardY + 6, cardWidth, cardHeight),
            0.08f,
            RoundSegments,
            new Color(0, 0, 0, 28)
        );
        Raylib.DrawRectangleRounded(
            new Rectangle(cardX, cardY, cardWidth, cardHeight),
            0.08f,
            RoundSegments,
            palette.SurfaceCard
        );

        // Titolo e sottotitolo
        const string title = "2048";
        const int titleSize = 64;
        int titleW = Raylib.MeasureText(title, titleSize);
        Raylib.DrawText(title, centerX - titleW / 2, cardY + 26, titleSize, palette.TitleText);

        const string subtitle = "Unisci le tessere e raggiungi 2048";
        const int subtitleSize = 16;
        int subtitleW = Raylib.MeasureText(subtitle, subtitleSize);
        Raylib.DrawText(subtitle, centerX - subtitleW / 2, cardY + 98, subtitleSize, palette.MutedText);

        // Badge record
        string bestText = $"RECORD MIGLIORE: {bestScore}";
        const int bestSize = 15;
        int bestW = Raylib.MeasureText(bestText, bestSize);
        int badgeW = bestW + 28;
        int badgeH = 30;
        var badgeRect = new Rectangle(centerX - badgeW / 2f, cardY + 128, badgeW, badgeH);
        Raylib.DrawRectangleRounded(badgeRect, 0.4f, RoundSegments, palette.HudPanel);
        Raylib.DrawText(
            bestText,
            centerX - bestW / 2,
            (int)(badgeRect.Y + (badgeH - bestSize) / 2f),
            bestSize,
            palette.HudValue
        );

        // Bottoni menu principale
        int btnWidth = Math.Min(280, cardWidth - 64);
        int btnHeight = 52;
        int btnGap = 14;
        int startY = cardY + 178;
        int btnX = centerX - btnWidth / 2;

        if (DrawButton(new Rectangle(btnX, startY, btnWidth, btnHeight), "Gioca", ButtonRole.Primary, palette, mousePos, clicked))
        {
            nextScreen = ScreenMode.Playing;
            return true;
        }

        if (DrawButton(new Rectangle(btnX, startY + (btnHeight + btnGap), btnWidth, btnHeight), "Opzioni", ButtonRole.Secondary, palette, mousePos, clicked))
        {
            nextScreen = ScreenMode.Options;
            return true;
        }

        if (DrawButton(new Rectangle(btnX, startY + (btnHeight + btnGap) * 2, btnWidth, btnHeight), "Come giocare", ButtonRole.Secondary, palette, mousePos, clicked))
        {
            nextScreen = ScreenMode.HowToPlay;
            return true;
        }

        if (DrawButton(new Rectangle(btnX, startY + (btnHeight + btnGap) * 3, btnWidth, btnHeight), "Esci", ButtonRole.Danger, palette, mousePos, clicked))
        {
            requestExit = true;
            return true;
        }

        return false;
    }

    public bool DrawHowToPlay(
        int screenWidth,
        int screenHeight,
        GameSettings settings,
        out bool goBack)
    {
        goBack = false;
        var palette = ThemePalette.GetPalette(settings.ThemeMode);
        Raylib.ClearBackground(palette.Background);

        Vector2 mousePos = Raylib.GetMousePosition();
        bool clicked = Raylib.IsMouseButtonReleased(MouseButton.Left);

        int centerX = screenWidth / 2;
        int cardWidth = Math.Min(480, screenWidth - Padding * 2);
        int cardHeight = Math.Min(540, screenHeight - Padding * 2);
        int cardX = centerX - cardWidth / 2;
        int cardY = (screenHeight - cardHeight) / 2;

        Raylib.DrawRectangleRounded(
            new Rectangle(cardX, cardY, cardWidth, cardHeight),
            0.08f,
            RoundSegments,
            palette.SurfaceCard
        );

        const string heading = "Come giocare";
        const int headingSize = 36;
        int headingW = Raylib.MeasureText(heading, headingSize);
        Raylib.DrawText(heading, centerX - headingW / 2, cardY + 28, headingSize, palette.TitleText);

        string[] rules =
        [
            "1. Usa le Frecce direzionali o WASD per spostare le tessere.",
            "2. Le tessere con lo stesso numero si fondono sommando i valori.",
            "3. Ogni fusione aggiunge punti al tuo punteggio attuale.",
            "4. Raggiungi la tessera 2048 per vincere (puoi anche continuare).",
            "5. Tasto R per riavviare la partita in corso; ESC per tornare indietro.",
            "6. Puoi uscire dal gioco in qualsiasi momento dal bottone Esci."
        ];

        int textX = cardX + 28;
        int textY = cardY + 90;
        int maxTextWidth = cardWidth - 56;

        foreach (string rule in rules)
        {
            DrawWrappedText(rule, textX, textY, maxTextWidth, 17, 22, palette.BodyText);
            textY += 54;
        }

        int btnW = 200;
        int btnH = 46;
        if (DrawButton(
            new Rectangle(centerX - btnW / 2f, cardY + cardHeight - 70, btnW, btnH),
            "Menu principale",
            ButtonRole.Primary,
            palette,
            mousePos,
            clicked))
        {
            goBack = true;
            return true;
        }

        return false;
    }

    public void DrawOptions(
        int screenWidth,
        int screenHeight,
        GameSettings settings,
        out bool settingsChanged,
        out bool goBack)
    {
        settingsChanged = false;
        goBack = false;

        var palette = ThemePalette.GetPalette(settings.ThemeMode);
        Raylib.ClearBackground(palette.Background);

        Vector2 mousePos = Raylib.GetMousePosition();
        bool clicked = Raylib.IsMouseButtonReleased(MouseButton.Left);

        int centerX = screenWidth / 2;
        int cardWidth = Math.Min(460, screenWidth - Padding * 2);
        int cardHeight = Math.Min(500, screenHeight - Padding * 2);
        int cardX = centerX - cardWidth / 2;
        int cardY = (screenHeight - cardHeight) / 2;

        Raylib.DrawRectangleRounded(
            new Rectangle(cardX, cardY, cardWidth, cardHeight),
            0.08f,
            RoundSegments,
            palette.SurfaceCard
        );

        const string heading = "Opzioni";
        const int headingSize = 36;
        int headingW = Raylib.MeasureText(heading, headingSize);
        Raylib.DrawText(heading, centerX - headingW / 2, cardY + 26, headingSize, palette.TitleText);

        int rowX = cardX + 28;
        int rowW = cardWidth - 56;
        int y = cardY + 92;

        // Opzione 1: Dimensione griglia
        Raylib.DrawText("Dimensione griglia", rowX, y, 18, palette.BodyText);
        y += 30;
        int halfW = (rowW - 12) / 2;

        if (DrawButton(
            new Rectangle(rowX, y, halfW, 44),
            "4x4 Classica",
            settings.GridSize == 4 ? ButtonRole.Primary : ButtonRole.Secondary,
            palette,
            mousePos,
            clicked) && settings.GridSize != 4)
        {
            settings.GridSize = 4;
            settingsChanged = true;
        }

        if (DrawButton(
            new Rectangle(rowX + halfW + 12, y, halfW, 44),
            "5x5 Grande",
            settings.GridSize == 5 ? ButtonRole.Primary : ButtonRole.Secondary,
            palette,
            mousePos,
            clicked) && settings.GridSize != 5)
        {
            settings.GridSize = 5;
            settingsChanged = true;
        }

        // Opzione 2: Tema colori
        y += 66;
        Raylib.DrawText("Tema visivo", rowX, y, 18, palette.BodyText);
        y += 30;

        if (DrawButton(
            new Rectangle(rowX, y, halfW, 44),
            "Classico",
            settings.ThemeMode == ColorThemeMode.Classic ? ButtonRole.Primary : ButtonRole.Secondary,
            palette,
            mousePos,
            clicked) && settings.ThemeMode != ColorThemeMode.Classic)
        {
            settings.ThemeMode = ColorThemeMode.Classic;
            settingsChanged = true;
        }

        if (DrawButton(
            new Rectangle(rowX + halfW + 12, y, halfW, 44),
            "Midnight",
            settings.ThemeMode == ColorThemeMode.Midnight ? ButtonRole.Primary : ButtonRole.Secondary,
            palette,
            mousePos,
            clicked) && settings.ThemeMode != ColorThemeMode.Midnight)
        {
            settings.ThemeMode = ColorThemeMode.Midnight;
            settingsChanged = true;
        }

        // Opzione 3: Suggerimento comandi
        y += 66;
        Raylib.DrawText("Suggerimento comandi in gioco", rowX, y, 18, palette.BodyText);
        y += 30;

        if (DrawButton(
            new Rectangle(rowX, y, rowW, 44),
            settings.ShowControlsHint ? "Mostra comandi: ON" : "Mostra comandi: OFF",
            settings.ShowControlsHint ? ButtonRole.Primary : ButtonRole.Secondary,
            palette,
            mousePos,
            clicked))
        {
            settings.ShowControlsHint = !settings.ShowControlsHint;
            settingsChanged = true;
        }

        int backW = 200;
        int backH = 46;
        if (DrawButton(
            new Rectangle(centerX - backW / 2f, cardY + cardHeight - 66, backW, backH),
            "Menu principale",
            ButtonRole.Secondary,
            palette,
            mousePos,
            clicked))
        {
            goBack = true;
        }
    }

    public void DrawGame(
        GameBoard board,
        GameSettings settings,
        int screenWidth,
        int screenHeight,
        out bool requestMainMenu,
        out bool requestRestart,
        out bool requestContinue,
        out bool requestExit)
    {
        requestMainMenu = false;
        requestRestart = false;
        requestContinue = false;
        requestExit = false;

        var palette = ThemePalette.GetPalette(settings.ThemeMode);
        Raylib.ClearBackground(palette.Background);

        Vector2 mousePos = Raylib.GetMousePosition();
        bool clicked = Raylib.IsMouseButtonReleased(MouseButton.Left);

        DrawTopBar(
            board.State,
            palette,
            screenWidth,
            mousePos,
            clicked,
            out bool requestMainMenuFromTopBar,
            out requestRestart,
            out bool requestExitFromTopBar
        );

        if (requestMainMenuFromTopBar) requestMainMenu = true;
        if (requestExitFromTopBar) requestExit = true;

        DrawBoardGrid(board, settings.ThemeMode, screenWidth, screenHeight, settings.ShowControlsHint);

        bool requestMainMenuFromOverlay = false;
        bool requestExitFromOverlay = false;

        if (board.State.Status == GameStatus.Won)
        {
            DrawEndOverlay(
                screenWidth,
                screenHeight,
                palette,
                mousePos,
                clicked,
                isWin: true,
                out requestMainMenuFromOverlay,
                out requestExitFromOverlay,
                out requestContinue
            );

            if (requestMainMenuFromOverlay) requestMainMenu = true;
            if (requestExitFromOverlay) requestExit = true;
        }
        else if (board.State.Status == GameStatus.GameOver)
        {
            DrawEndOverlay(
                screenWidth,
                screenHeight,
                palette,
                mousePos,
                clicked,
                isWin: false,
                out requestMainMenuFromOverlay,
                out requestExitFromOverlay,
                out _
            );

            if (requestMainMenuFromOverlay) requestMainMenu = true;
            if (requestExitFromOverlay) requestExit = true;
        }
    }

    private static void DrawTopBar(
        GameState state,
        PaletteColors palette,
        int screenWidth,
        Vector2 mousePos,
        bool clicked,
        out bool requestMainMenu,
        out bool requestRestart,
        out bool requestExit)
    {
        requestMainMenu = false;
        requestRestart = false;
        requestExit = false;

        const string title = "2048";
        const int titleFontSize = 48;
        Raylib.DrawText(title, Padding, Padding + 4, titleFontSize, palette.TitleText);

        // Bottone Esci sempre accessibile in qualsiasi momento in alto a destra
        const int exitBtnW = 76;
        const int exitBtnH = 34;
        int exitBtnX = screenWidth - Padding - exitBtnW;
        int topBtnY = Padding + 2;

        if (DrawButton(new Rectangle(exitBtnX, topBtnY, exitBtnW, exitBtnH), "Esci", ButtonRole.Danger, palette, mousePos, clicked))
        {
            requestExit = true;
        }

        // Bottoni rapidi Menu e Nuova partita sotto il tasto Esci
        const int miniBtnGap = 8;
        const int miniBtnW = 76;
        const int miniBtnH = 28;
        int miniBtnY = topBtnY + exitBtnH + 6;
        int menuBtnX = screenWidth - Padding - miniBtnW * 2 - miniBtnGap;
        int restartBtnX = screenWidth - Padding - miniBtnW;

        if (DrawButton(new Rectangle(menuBtnX, miniBtnY, miniBtnW, miniBtnH), "Menu", ButtonRole.Secondary, palette, mousePos, clicked))
        {
            requestMainMenu = true;
        }

        if (DrawButton(new Rectangle(restartBtnX, miniBtnY, miniBtnW, miniBtnH), "Riavvia", ButtonRole.Primary, palette, mousePos, clicked))
        {
            requestRestart = true;
        }

        // Box Score e Best a sinistra dei bottoni rapidi
        const int boxWidth = 96;
        const int boxHeight = 68;
        const int boxGap = 8;
        int rightClusterLeft = menuBtnX - 12;
        int bestBoxX = rightClusterLeft - boxWidth;
        int scoreBoxX = bestBoxX - boxGap - boxWidth;
        int boxY = Padding + 2;

        if (scoreBoxX > Padding + Raylib.MeasureText(title, titleFontSize) + 12)
        {
            DrawStatBox(scoreBoxX, boxY, boxWidth, boxHeight, "SCORE", state.Score, palette);
            DrawStatBox(bestBoxX, boxY, boxWidth, boxHeight, "BEST", state.BestScore, palette);
        }
    }

    private static void DrawStatBox(int x, int y, int width, int height, string label, int value, PaletteColors palette)
    {
        var rect = new Rectangle(x, y, width, height);
        Raylib.DrawRectangleRounded(rect, CornerRoundness, RoundSegments, palette.HudPanel);

        const int labelFontSize = 13;
        int labelWidth = Raylib.MeasureText(label, labelFontSize);
        Raylib.DrawText(
            label,
            x + (width - labelWidth) / 2,
            y + 9,
            labelFontSize,
            palette.HudLabel
        );

        string valueText = value.ToString();
        int valueFontSize = valueText.Length >= 6 ? 18 : 24;
        int valueWidth = Raylib.MeasureText(valueText, valueFontSize);
        Raylib.DrawText(
            valueText,
            x + (width - valueWidth) / 2,
            y + 30,
            valueFontSize,
            palette.HudValue
        );
    }

    private static void DrawBoardGrid(
        GameBoard board,
        ColorThemeMode themeMode,
        int screenWidth,
        int screenHeight,
        bool showControlsHint)
    {
        var palette = ThemePalette.GetPalette(themeMode);
        int hintReserve = showControlsHint ? 34 : 0;

        int boardTop = Padding + HeaderHeight;
        int availableWidth = screenWidth - Padding * 2;
        int availableHeight = screenHeight - boardTop - Padding - hintReserve;
        int boardSize = Math.Max(180, Math.Min(availableWidth, availableHeight));

        int boardLeft = (screenWidth - boardSize) / 2;
        var boardRect = new Rectangle(boardLeft, boardTop, boardSize, boardSize);
        Raylib.DrawRectangleRounded(boardRect, CornerRoundness, RoundSegments, palette.BoardBackground);

        int gridSize = board.Size;
        int gap = gridSize >= 5 ? 8 : GridGap;
        float cellSize = (boardSize - gap * (gridSize + 1)) / (float)gridSize;

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                float cellX = boardLeft + gap + col * (cellSize + gap);
                float cellY = boardTop + gap + row * (cellSize + gap);
                var cellRect = new Rectangle(cellX, cellY, cellSize, cellSize);

                int tileValue = board.GetTile(row, col);
                Color tileColor = ThemePalette.GetTileColor(tileValue, themeMode);
                Raylib.DrawRectangleRounded(cellRect, CornerRoundness, RoundSegments, tileColor);

                if (tileValue != 0)
                {
                    DrawTileValue(tileValue, cellRect, themeMode);
                }
            }
        }

        if (showControlsHint)
        {
            const string hint = "Frecce / WASD: muovi   •   R: riavvia   •   Esci sempre disponibile in alto";
            const int hintSize = 14;
            int hintW = Raylib.MeasureText(hint, hintSize);
            Raylib.DrawText(
                hint,
                (screenWidth - hintW) / 2,
                boardTop + boardSize + 10,
                hintSize,
                palette.MutedText
            );
        }
    }

    private static void DrawTileValue(int value, Rectangle cellRect, ColorThemeMode themeMode)
    {
        string text = value.ToString();

        float scale = text.Length switch
        {
            1 => 0.46f,
            2 => 0.42f,
            3 => 0.34f,
            4 => 0.28f,
            _ => 0.22f
        };

        int fontSize = Math.Max(14, (int)(cellRect.Height * scale));
        int textWidth = Raylib.MeasureText(text, fontSize);

        int textX = (int)(cellRect.X + (cellRect.Width - textWidth) / 2f);
        int textY = (int)(cellRect.Y + (cellRect.Height - fontSize) / 2f);

        Raylib.DrawText(text, textX, textY, fontSize, ThemePalette.GetTileTextColor(value, themeMode));
    }

    private static void DrawEndOverlay(
        int screenWidth,
        int screenHeight,
        PaletteColors palette,
        Vector2 mousePos,
        bool clicked,
        bool isWin,
        out bool requestMainMenu,
        out bool requestExit,
        out bool requestContinue)
    {
        requestMainMenu = false;
        requestExit = false;
        requestContinue = false;

        Color overlayColor = isWin ? palette.OverlayWin : palette.OverlayGameOver;
        Raylib.DrawRectangle(0, 0, screenWidth, screenHeight, overlayColor);

        int centerX = screenWidth / 2;
        int centerY = screenHeight / 2;

        string headline = isWin ? "Hai vinto!" : "Game Over!";
        const int headlineSize = 48;
        int headlineW = Raylib.MeasureText(headline, headlineSize);
        Color headlineColor = isWin ? Color.White : palette.TitleText;
        Raylib.DrawText(headline, centerX - headlineW / 2, centerY - 110, headlineSize, headlineColor);

        int currentY = centerY - 38;
        const int btnW = 240;
        const int btnH = 48;
        const int btnGap = 12;
        int btnX = centerX - btnW / 2;

        if (isWin)
        {
            if (DrawButton(new Rectangle(btnX, currentY, btnW, btnH), "Continua a giocare", ButtonRole.Primary, palette, mousePos, clicked))
            {
                requestContinue = true;
            }
            currentY += btnH + btnGap;
        }

        // I 2 bottoni richiesti: Menu principale oppure Esci dal gioco
        if (DrawButton(new Rectangle(btnX, currentY, btnW, btnH), "Menu principale", ButtonRole.Secondary, palette, mousePos, clicked))
        {
            requestMainMenu = true;
        }

        currentY += btnH + btnGap;

        if (DrawButton(new Rectangle(btnX, currentY, btnW, btnH), "Esci dal gioco", ButtonRole.Danger, palette, mousePos, clicked))
        {
            requestExit = true;
        }
    }

    private static bool DrawButton(
        Rectangle bounds,
        string label,
        ButtonRole role,
        PaletteColors palette,
        Vector2 mousePos,
        bool clicked)
    {
        bool hovered = Raylib.CheckCollisionPointRec(mousePos, bounds);
        bool pressedNow = hovered && Raylib.IsMouseButtonDown(MouseButton.Left);

        Color fill = role switch
        {
            ButtonRole.Primary => hovered ? palette.PrimaryButtonHover : palette.PrimaryButton,
            ButtonRole.Danger => hovered ? palette.DangerButtonHover : palette.DangerButton,
            _ => hovered ? palette.SecondaryButtonHover : palette.SecondaryButton
        };

        float offsetY = pressedNow ? 2f : (hovered ? -1f : 0f);
        var drawRect = new Rectangle(bounds.X, bounds.Y + offsetY, bounds.Width, bounds.Height);

        Raylib.DrawRectangleRounded(
            new Rectangle(drawRect.X, drawRect.Y + 3, drawRect.Width, drawRect.Height),
            0.22f,
            RoundSegments,
            new Color(0, 0, 0, 35)
        );
        Raylib.DrawRectangleRounded(drawRect, 0.22f, RoundSegments, fill);

        int fontSize = bounds.Height <= 32 ? 14 : 18;
        int textW = Raylib.MeasureText(label, fontSize);
        int textX = (int)(drawRect.X + (drawRect.Width - textW) / 2f);
        int textY = (int)(drawRect.Y + (drawRect.Height - fontSize) / 2f);

        Raylib.DrawText(label, textX, textY, fontSize, palette.ButtonText);

        return hovered && clicked;
    }

    private static void DrawWrappedText(
        string text,
        int x,
        int y,
        int maxWidth,
        int fontSize,
        int lineHeight,
        Color color)
    {
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string currentLine = string.Empty;
        int currentY = y;

        foreach (string word in words)
        {
            string candidate = string.IsNullOrEmpty(currentLine) ? word : $"{currentLine} {word}";
            if (Raylib.MeasureText(candidate, fontSize) <= maxWidth)
            {
                currentLine = candidate;
            }
            else
            {
                Raylib.DrawText(currentLine, x, currentY, fontSize, color);
                currentY += lineHeight;
                currentLine = word;
            }
        }

        if (!string.IsNullOrEmpty(currentLine))
        {
            Raylib.DrawText(currentLine, x, currentY, fontSize, color);
        }
    }
}