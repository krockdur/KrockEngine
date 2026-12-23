using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
//test
namespace MyMGPixelEngine;

internal class FrameBuffer
{
    /// <summary>
    /// Stores the framebuffer pixel data.
    /// </summary>
    private readonly int[] _framebuffer;

    /// <summary>
    /// Stores the pixel colors for the frame.
    /// </summary>
    private Color[] _pixels;


    /// <summary>
    /// Gets the width of the frame buffer in pixels.
    /// </summary>
    public readonly int Width;


    /// <summary>
    /// Gets the height.
    /// </summary>
    public readonly int Height;


    /// <summary>
    /// The texture associated with this instance.
    /// </summary>
    private readonly Texture2D texture;


    /// <summary>
    /// Gets the texture associated with this object.
    /// </summary>
    public Texture2D Texture => texture;


    /// <summary>
    /// Initializes a frame buffer with the specified dimensions and graphics device.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device used to create the frame buffer texture.</param>
    /// <param name="width">The width of the frame buffer.</param>
    /// <param name="height">The height of the frame buffer.</param>
    public FrameBuffer(GraphicsDevice graphicsDevice, int width, int height)
    {
        Width = width;
        Height = height;

        _framebuffer = new int[width * height];
        _pixels = new Color[_framebuffer.Length];

        texture = new Texture2D(graphicsDevice, width, height);
    }


    /// <summary>
    /// Clears the framebuffer by filling every pixel with black.
    /// </summary>
    public void Clear()
    {
        Array.Fill(_framebuffer, ColorList.Black);  // Remplir le tableau de pixels avec le pixel de fond
    }


    /// <summary>
    /// Sets the color of a pixel in the framebuffer.
    /// </summary>
    /// <remarks>Pixels outside the framebuffer bounds are ignored.</remarks>
    /// <param name="x">The horizontal coordinate of the pixel.</param>
    /// <param name="y">The vertical coordinate of the pixel.</param>
    /// <param name="color">The color value to assign to the pixel.</param>
    public void SetPixel(int x, int y, int color)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return;

        _framebuffer[y * Width + x] = color;
    }


    /// <summary>
    /// Gets the pixel value at the specified coordinates.
    /// </summary>
    /// <param name="x">The horizontal coordinate of the pixel.</param>
    /// <param name="y">The vertical coordinate of the pixel.</param>
    /// <returns>The pixel value at the specified coordinates.</returns>
    public int GetPixel(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return 0;

        return _framebuffer[y * Width + x];
    }


    /// <summary>
    /// Copies a pixel map onto the framebuffer at the specified position.
    /// </summary>
    /// <remarks>Pixels outside the framebuffer bounds are ignored.</remarks>
    /// <param name="positionX">The horizontal position of the pixel map's top-left corner.</param>
    /// <param name="positionY">The vertical position of the pixel map's top-left corner.</param>
    /// <param name="picture">The pixel map to copy onto the framebuffer.</param>
    public void AddPicture(int positionX, int positionY, PixelMap picture)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                int destX = x + positionX;
                int destY = y + positionY;

                if (destX >= 0 && destX < Width && destY >= 0 && destY < Height)
                {
                    _framebuffer[destY * Width + destX] = picture.GetPicture()[y, x];
                }
                else
                {
                    //Debug.WriteLine("dring");
                }
            }
        }
    }

  
    /// <summary>
    /// Uploads the framebuffer pixels to the texture.
    /// </summary>
    public void Upload()
    {
        BufferToPixels();
        texture.SetData(_pixels);
    }

  
    /// <summary>
    /// Converts an array of color indices into an array of colors.
    /// </summary>
    /// <param name="mapbuffer">The array of color indices to convert.</param>
    /// <returns>An array containing the colors corresponding to the supplied indices.</returns>
    public void BufferToPixels()
    {
        for (int i = 0; i < _framebuffer.Length; i++)
        {
            _pixels[i] = ColorList.GetColorByIndex(_framebuffer[i]);
        }
    }

}

