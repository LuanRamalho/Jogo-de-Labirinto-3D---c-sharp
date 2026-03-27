using System;
using System.Collections.Generic;

namespace Jogo_de_Labirinto_3D
{
    public class MazeGenerator
    {
        public int[,] Grid { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }

        public MazeGenerator(int width, int height)
        {
            Width = width;
            Height = height;
            Grid = new int[width, height];
            
            Initialize(); // CRÍTICO: Preencher com paredes ANTES de gerar o caminho!
            Generate(1, 1);
            
            // Define a saída (valor 2)
            Grid[width - 2, height - 2] = 2;
        }

        public void Initialize()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    Grid[x, y] = 1; // Tudo começa como parede (1)
        }

        private void Generate(int x, int y)
        {
            Grid[x, y] = 0; // 0 = Caminho livre
            var rand = new Random();
            var dirs = new List<int[]> {
                new int[] { 0, -2 }, new int[] { 2, 0 },
                new int[] { 0, 2 }, new int[] { -2, 0 }
            };

            // Embaralha direções
            for (int i = 0; i < dirs.Count; i++)
            {
                int temp = rand.Next(dirs.Count);
                var d = dirs[i];
                dirs[i] = dirs[temp];
                dirs[temp] = d;
            }

            foreach (var dir in dirs)
            {
                int nx = x + dir[0];
                int ny = y + dir[1];

                if (nx > 0 && nx < Width - 1 && ny > 0 && ny < Height - 1 && Grid[nx, ny] == 1)
                {
                    Grid[x + dir[0] / 2, y + dir[1] / 2] = 0; // Derruba a parede
                    Generate(nx, ny);
                }
            }
        }
    }
}