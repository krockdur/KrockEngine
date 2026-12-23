using Microsoft.Xna.Framework;

namespace MyMGPixelEngine;

public static class ColorList
{
    public const int Black = 0;
    public const int Brown = 1;
    public const int Red = 2;
    public const int Blue = 3;
    public const int MidnightBlue = 4;
    public const int TaupeGray = 5;
    public const int Orange = 6;
    public const int DarkGray = 7;
    public const int Purple = 8;
    public const int LightGray = 9;
    public const int Yellow = 10;
    public const int Pink = 11;
    public const int ForestGreen = 12;
    public const int White = 13;
    public const int Green = 14;
    public const int Peach = 15;

    public static Color GetColorByIndex(int index)
    {
        Color returnColor = new Color(0, 0, 0);

        switch (index)
        {
            case ColorList.Black:
                returnColor = new Color(0, 0, 0);
                break;
            case ColorList.MidnightBlue:
                returnColor = new Color(29, 43, 83);
                break;
            case ColorList.Purple:
                returnColor = new Color(126, 37, 83);
                break;
            case ColorList.ForestGreen:
                returnColor = new Color(0, 135, 81);
                break;
            case ColorList.Brown:
                returnColor = new Color(171, 82, 54);
                break;
            case ColorList.TaupeGray:
                returnColor = new Color(95, 87, 79);
                break;
            case ColorList.LightGray:
                returnColor = new Color(194, 195, 199);
                break;
            case ColorList.White:
                returnColor = new Color(255, 241, 232);
                break;
            case ColorList.Red:
                returnColor = new Color(255, 0, 77);
                break;
            case ColorList.Orange:
                returnColor = new Color(255, 163, 0);
                break;
            case ColorList.Yellow:
                returnColor = new Color(255, 236, 39);
                break;
            case ColorList.Green:
                returnColor = new Color(0, 228, 54);
                break;
            case ColorList.Blue:
                returnColor = new Color(41, 173, 255);
                break;
            case ColorList.DarkGray:
                returnColor = new Color(131, 118, 156);
                break;
            case ColorList.Pink:
                returnColor = new Color(255, 119, 168);
                break;
            case ColorList.Peach:
                returnColor = new Color(255, 204, 170);
                break;
        }

        return returnColor;
    }

}