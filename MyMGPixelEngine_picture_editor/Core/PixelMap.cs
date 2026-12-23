using System;
using System.Globalization;
using System.IO;

namespace MyMGPixelEngine;
// Classe représentant une carte de pixels
internal class PixelMap
{
    /// <summary>
    /// Stores the pixel data in a two-dimensional integer array.
    /// </summary>
    private int[,] picture;

    public int Width { get; set; }
    public int Height { get; set; }


    public PixelMap()
    {

    }

    // constructeur à partir d'un tableau
    public PixelMap(int width, int height, int[,] picture)
    {
        Width = width;
        Height = height;

        this.picture = picture;
    }

    // Constructeur à partir d'un fichier
    public PixelMap(string path)
    {
        SetPictureFromFile(path);
    }

    /// <summary>
    /// Loads picture dimensions and pixel data from a text file.
    /// </summary>
    /// <remarks>The file must contain the width and height on separate lines, followed by one line of integer
    /// pixel values per row.</remarks>
    /// <param name="path">The path to the text file containing the picture data.</param>
    public void SetPictureFromFile(string path)
    {
        using (StreamReader reader = new StreamReader(path))
        {
            // Lecture de la largeur et de la hauteur
            string widthLine = reader.ReadLine();
            string heightLine = reader.ReadLine();

            if (widthLine != null && heightLine != null)
            {
                Width = int.Parse(widthLine);
                Height = int.Parse(heightLine);

                // Initialisation du tableau de pixels
                this.picture = new int[Height, Width];

                int j = 0;
                string line;

                // On lit les lignes jusqu'à atteindre la hauteur demandée
                while (j < Height && (line = reader.ReadLine()) != null)
                {
                    // On découpe la ligne par les espaces
                    // StringSplitOptions.RemoveEmptyEntries permet d'ignorer les espaces doubles
                    string[] values = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < Width && i < values.Length; i++)
                    {
                        // On convertit chaque élément du tableau de mots en entier
                        this.picture[j, i] = int.Parse(values[i]);
                    }
                    j++;
                }
            }
        }
    }


    /// <summary>
    /// Saves the image dimensions and pixel data to a text file.
    /// </summary>
    /// <param name="path">The path of the file to save.</param>
    public void Save(string path)
    {
        using (StreamWriter writer = new StreamWriter(path))
        {
            // Ecriture de la largeur et de la hauteur de l'image
            writer.WriteLine(Width);
            writer.WriteLine(Height);

            // Ecriture de chaque pixel de l'image
            for (int j = 0; j < Height; j++)
            {
                for (int i = 0; i < Width; i++)
                {
                    writer.Write(picture[j, i]);
                }
                writer.Write("\r\n");
            }

        }

    }



    // Méthode pour récupérer le tableau de pixels
    public int[,] GetPicture()
    {
        return picture;
    }
}