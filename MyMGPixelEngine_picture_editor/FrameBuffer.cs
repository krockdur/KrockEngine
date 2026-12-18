using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyMGPixelEngine;

internal class FrameBuffer
{
    public readonly int Width;
    public readonly int Height;

    private readonly int[] _framebuffer;
    private readonly Texture2D texture;

    public Texture2D Texture => texture;

    public FrameBuffer(GraphicsDevice graphicsDevice, int width, int height)
    {
        Width = width;
        Height = height;

        _framebuffer = new int[width * height];

        texture = new Texture2D(graphicsDevice, width, height);
    }

    public void Clear()
    {
        Array.Fill(_framebuffer, ColorList.Black);  // Remplir le tableau de pixels avec le pixel de fond
    }

    public void SetPixel(int x, int y, int color)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return;

        _framebuffer[y * Width + x] = color;
    }

    public int GetPixel(int x, int y)
    {
        return _framebuffer[y * Width + x];
    }

    public void addPicture(int positionX, int positionY, PixelMap picture)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                int destX = x + positionX;
                int destY = y + positionY;

                if (destX >= 0 && destX < Width && destY >= 0 && destY < Height)
                {
                    _framebuffer[destY * Width + destX] = picture.getPicture()[y, x];
                }
                else
                {
                    Debug.WriteLine("dring");
                }
            }
        }
    }

    public void Upload()
    {
        texture.SetData(BufferToPixels(_framebuffer));
    }
    public Color[] BufferToPixels(int[] mapbuffer)
    {
        Color[] pixels = new Color[mapbuffer.Length];
        for (int i = 0; i < mapbuffer.Length; i++)
        {
            switch (mapbuffer[i])
            {
                case ColorList.Black:
                    pixels[i] = new Color(0, 0, 0);
                    break;
                case ColorList.MidnightBlue:
                    pixels[i] = new Color(29, 43, 83);
                    break;
                case ColorList.Purple:
                    pixels[i] = new Color(126, 37, 83);
                    break;
                case ColorList.ForestGreen:
                    pixels[i] = new Color(0, 135, 81);
                    break;
                case ColorList.Brown:
                    pixels[i] = new Color(171, 82, 54);
                    break;
                case ColorList.TaupeGray:
                    pixels[i] = new Color(95, 87, 79);
                    break;
                case ColorList.LightGray:
                    pixels[i] = new Color(194, 195, 199);
                    break;
                case ColorList.White:
                    pixels[i] = new Color(255, 241, 232);
                    break;
                case ColorList.Red:
                    pixels[i] = new Color(255, 0, 77);
                    break;
                case ColorList.Orange:
                    pixels[i] = new Color(255, 163, 0);
                    break;
                case ColorList.Yellow:
                    pixels[i] = new Color(255, 236, 39);
                    break;
                case ColorList.Green:
                    pixels[i] = new Color(0, 228, 54);
                    break;
                case ColorList.Blue:
                    pixels[i] = new Color(41, 173, 255);
                    break;
                case ColorList.DarkGray:
                    pixels[i] = new Color(131, 118, 156);
                    break;
                case ColorList.Pink:
                    pixels[i] = new Color(255, 119, 168);
                    break;
                case ColorList.Peach:
                    pixels[i] = new Color(255, 204, 170);
                    break;
            }
        }
        return pixels;
    }

}

