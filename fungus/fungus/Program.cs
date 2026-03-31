using System.Security.Principal;

namespace fungus
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Engine game = new Engine();

            Console.ReadLine();
            Console.CursorVisible = false;

            game.CreateField(150, 100);
            game.PrepareTiles();
            game.ClearField();

            generateWorld();

            while (true)
            {
                Console.SetCursorPosition(0, 0);
                Console.WriteLine(game.RenderField());
                Console.ReadLine();
                game.ClearField();
                generateWorld();
            }

            void generateWorld()
            {
                Random rnd = new Random();
                int yLevel = rnd.Next(2, 6);
                int yLevelLife = rnd.Next(-8, 8);
                int yWater = rnd.Next(0,5);

                for (int x = 0; x < game.Width; x++)
                {
                    for (int y = 0; y < game.Height; y++)
                    {
                        if (y < yLevel - yLevelLife)
                        {
                            game.SetTile(x, y, Tiles.Stone);

                        } 
                        else
                        if (y < yLevel)
                        {
                            game.SetTile(x, y, Tiles.Dirt);
                            if (yLevel < yWater-2)
                            {
                                game.SetTile(x, y, Tiles.Sand);
                            }
                        }
                        else
                        if (y == yLevel)
                        {
                            game.SetTile(x, y, Tiles.Grass);
                            if (yLevel-2 < yWater)
                            {
                                game.SetTile(x, y, Tiles.Sand);
                            }
                        }
                        else if (y < yWater)
                        {
                            game.SetTile(x, y, Tiles.Water);
                        }


                        
                    }
                    if (rnd.Next(0, 2) == 1)
                    {
                        yLevel += rnd.Next(-1, 2);
                    }
                    if (rnd.Next(0, 2) == 1)
                    {
                        yLevelLife += rnd.Next(-2, 3);
                        if (yLevelLife < 0 && rnd.Next(0, 2) == 1)
                        {
                            yLevel += Math.Abs(yLevelLife);
                            yLevelLife++;
                        }
                    }
                }
            }
        }
    }
}
