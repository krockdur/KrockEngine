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
            pixels[i] = ColorList.GetColorByIndex(mapbuffer[i]);
        }
        return pixels;
    }

}

