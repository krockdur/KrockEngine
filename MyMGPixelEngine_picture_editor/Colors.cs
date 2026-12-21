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
        Color retrunColor = new Color(0, 0, 0);

        switch (index)
        {
            case ColorList.Black:
                retrunColor = new Color(0, 0, 0);
                break;
            case ColorList.MidnightBlue:
                retrunColor = new Color(29, 43, 83);
                break;
            case ColorList.Purple:
                retrunColor = new Color(126, 37, 83);
                break;
            case ColorList.ForestGreen:
                retrunColor = new Color(0, 135, 81);
                break;
            case ColorList.Brown:
                retrunColor = new Color(171, 82, 54);
                break;
            case ColorList.TaupeGray:
                retrunColor = new Color(95, 87, 79);
                break;
            case ColorList.LightGray:
                retrunColor = new Color(194, 195, 199);
                break;
            case ColorList.White:
                retrunColor = new Color(255, 241, 232);
                break;
            case ColorList.Red:
                retrunColor = new Color(255, 0, 77);
                break;
            case ColorList.Orange:
                retrunColor = new Color(255, 163, 0);
                break;
            case ColorList.Yellow:
                retrunColor = new Color(255, 236, 39);
                break;
            case ColorList.Green:
                retrunColor = new Color(0, 228, 54);
                break;
            case ColorList.Blue:
                retrunColor = new Color(41, 173, 255);
                break;
            case ColorList.DarkGray:
                retrunColor = new Color(131, 118, 156);
                break;
            case ColorList.Pink:
                retrunColor = new Color(255, 119, 168);
                break;
            case ColorList.Peach:
                retrunColor = new Color(255, 204, 170);
                break;
        }

        return retrunColor;
    }

}