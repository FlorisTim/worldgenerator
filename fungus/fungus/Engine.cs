using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace fungus
{
    enum Tiles
    {
        Air,
        Grass,
        Dirt,
        Stone,
        Sand,
        Water
    }
    internal class Engine
    {
        public Dictionary<Tiles,Tile> AllTiles = new Dictionary<Tiles,Tile>();

        public int[][] foreground;
        public int[][] background;

        public int Width;
        public int Height;

        public void PrepareTiles()
        {
            AllTiles.Add(Tiles.Air, new([39, 39, 39, 39]));
            AllTiles.Add(Tiles.Grass, new([40, 40, 52, 52]));
            AllTiles.Add(Tiles.Dirt, new([52, 52, 52, 52]));
            AllTiles.Add(Tiles.Stone, new([102, 59, 59, 102]));
            AllTiles.Add(Tiles.Sand, new([11, 3, 3, 11]));
            AllTiles.Add(Tiles.Water, new([12, 12, 4, 4]));
        }

        public void CreateField(int width, int heigth)
        {
            Width = width;
            Height = heigth/2;

            foreground = new int[heigth][];
            background = new int[heigth][];

            for (int i = 0; i < foreground.Length; i++)
            {
                foreground[i] = new int[width];
                background[i] = new int[width];
            }
        }

        public string RenderField()
        {
            StringBuilder sb = new StringBuilder();

            int fcolor = 0;
            int bcolor = 0;
            sb.Append(Color(fcolor));
            sb.Append(Color(bcolor));

            for (int y = 0;y < Height;y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (foreground[y][x] != fcolor)
                    {
                        fcolor = foreground[y][x];
                        sb.Append(Color(fcolor));
                    }
                    if (foreground[y][x] != bcolor)
                    {
                        bcolor = background[y][x];
                        sb.Append(Color(bcolor, true));
                    }

                    sb.Append("▀");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        public void ClearField()
        {

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    SetTile(x, y, Tiles.Air);
                }

            }
        }



        public static string Color(int color, bool background = false)
        {
            if (background)
            {
                return "\u001b[48;5;" + color % 256 + "m";
            }
            return "\u001b[38;5;" + color % 256 + "m";
        }

        public void SetTile(int x, int y, Tiles tile)
        {
            Tile thisTile = AllTiles[tile];

            int[] colors = thisTile.Colors;

            y = 0 - y;
            y += Height;

            x *= 2;

            if (x >= 0 && y >= 0 && x < Width - 1 && y < Height)
            {
                foreground[y][x] = colors[0];
                foreground[y][x + 1] = colors[1];
                background[y][x] = colors[2];
                background[y][x + 1] = colors[3];
            }
        }

    }
    internal class Tile(int[] colors)
    {
        public int[] Colors = colors;
    }
}
