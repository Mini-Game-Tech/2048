using Raylib_cs;
using _2048.Core;

namespace _2048.Rendering;

public readonly record struct PaletteColors(
    Color Background,
    Color SurfaceCard,
    Color BoardBackground,
    Color EmptyCell,
    Color TitleText,
    Color BodyText,
    Color MutedText,
    Color HudPanel,
    Color HudLabel,
    Color HudValue,
    Color PrimaryButton,
    Color PrimaryButtonHover,
    Color SecondaryButton,
    Color SecondaryButtonHover,
    Color DangerButton,
    Color DangerButtonHover,
    Color ButtonText,
    Color DarkTileText,
    Color LightTileText,
    Color OverlayWin,
    Color OverlayGameOver
);

public static class ThemePalette
{
    private static readonly PaletteColors ClassicPalette = new(
        Background: new Color(250, 248, 239, 255),
        SurfaceCard: new Color(243, 238, 226, 255),
        BoardBackground: new Color(187, 173, 160, 255),
        EmptyCell: new Color(205, 193, 180, 255),
        TitleText: new Color(119, 110, 101, 255),
        BodyText: new Color(92, 84, 76, 255),
        MutedText: new Color(145, 134, 123, 255),
        HudPanel: new Color(187, 173, 160, 255),
        HudLabel: new Color(238, 228, 218, 255),
        HudValue: Color.White,
        PrimaryButton: new Color(143, 122, 102, 255),
        PrimaryButtonHover: new Color(163, 140, 118, 255),
        SecondaryButton: new Color(173, 158, 143, 255),
        SecondaryButtonHover: new Color(190, 176, 162, 255),
        DangerButton: new Color(196, 87, 68, 255),
        DangerButtonHover: new Color(214, 102, 82, 255),
        ButtonText: new Color(249, 246, 242, 255),
        DarkTileText: new Color(119, 110, 101, 255),
        LightTileText: new Color(249, 246, 242, 255),
        OverlayWin: new Color(237, 194, 46, 215),
        OverlayGameOver: new Color(238, 228, 218, 225)
    );

    private static readonly PaletteColors MidnightPalette = new(
        Background: new Color(20, 24, 33, 255),
        SurfaceCard: new Color(30, 36, 49, 255),
        BoardBackground: new Color(41, 49, 66, 255),
        EmptyCell: new Color(53, 63, 84, 255),
        TitleText: new Color(244, 246, 251, 255),
        BodyText: new Color(206, 214, 228, 255),
        MutedText: new Color(142, 154, 176, 255),
        HudPanel: new Color(36, 44, 60, 255),
        HudLabel: new Color(156, 170, 196, 255),
        HudValue: new Color(255, 214, 102, 255),
        PrimaryButton: new Color(79, 124, 255, 255),
        PrimaryButtonHover: new Color(102, 143, 255, 255),
        SecondaryButton: new Color(56, 67, 89, 255),
        SecondaryButtonHover: new Color(72, 85, 112, 255),
        DangerButton: new Color(214, 76, 94, 255),
        DangerButtonHover: new Color(232, 95, 112, 255),
        ButtonText: Color.White,
        DarkTileText: new Color(25, 30, 40, 255),
        LightTileText: Color.White,
        OverlayWin: new Color(32, 42, 64, 225),
        OverlayGameOver: new Color(22, 26, 36, 230)
    );

    public static PaletteColors GetPalette(ColorThemeMode mode) =>
        mode == ColorThemeMode.Midnight ? MidnightPalette : ClassicPalette;

    public static Color GetTileColor(int value, ColorThemeMode mode)
    {
        var palette = GetPalette(mode);
        if (value == 0) return palette.EmptyCell;

        if (mode == ColorThemeMode.Midnight)
        {
            return value switch
            {
                2 => new Color(66, 82, 115, 255),
                4 => new Color(78, 99, 140, 255),
                8 => new Color(224, 122, 76, 255),
                16 => new Color(229, 95, 76, 255),
                32 => new Color(224, 72, 98, 255),
                64 => new Color(198, 56, 118, 255),
                128 => new Color(235, 192, 74, 255),
                256 => new Color(238, 178, 56, 255),
                512 => new Color(242, 162, 42, 255),
                1024 => new Color(245, 145, 32, 255),
                2048 => new Color(255, 214, 70, 255),
                _ => new Color(138, 92, 246, 255)
            };
        }

        return value switch
        {
            2 => new Color(238, 228, 218, 255),
            4 => new Color(237, 224, 200, 255),
            8 => new Color(242, 177, 121, 255),
            16 => new Color(245, 149, 99, 255),
            32 => new Color(246, 124, 95, 255),
            64 => new Color(246, 94, 59, 255),
            128 => new Color(237, 207, 114, 255),
            256 => new Color(237, 204, 97, 255),
            512 => new Color(237, 200, 80, 255),
            1024 => new Color(237, 197, 63, 255),
            2048 => new Color(237, 194, 46, 255),
            _ => new Color(60, 58, 50, 255)
        };
    }

    public static Color GetTileTextColor(int value, ColorThemeMode mode)
    {
        var palette = GetPalette(mode);
        if (mode == ColorThemeMode.Midnight)
            return value <= 4 ? palette.LightTileText : palette.DarkTileText;

        return value <= 4 ? palette.DarkTileText : palette.LightTileText;
    }
}