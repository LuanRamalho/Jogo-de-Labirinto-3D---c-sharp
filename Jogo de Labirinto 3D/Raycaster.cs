using System;
using System.Drawing;

namespace Jogo_de_Labirinto_3D
{
    public class Raycaster
    {
        private int width, height;
        private Brush skyBrush = new SolidBrush(Color.DarkBlue);
        private Brush floorBrush = new SolidBrush(Color.SaddleBrown);
        private Brush moonBrush = new SolidBrush(Color.LightYellow);
        private Pen wallPen = new Pen(Color.ForestGreen);
        private Pen darkWallPen = new Pen(Color.DarkGreen);
        private Font uiFont = new Font("Consolas", 16, FontStyle.Bold);

        public Raycaster(int screenWidth, int screenHeight)
        {
            width = screenWidth;
            height = screenHeight;
        }

        public void Render(Graphics g, Player p, MazeGenerator maze, double timeRemaining)
        {
            g.FillRectangle(skyBrush, 0, 0, width, height / 2);
            g.FillRectangle(floorBrush, 0, height / 2, width, height / 2);

            g.FillEllipse(moonBrush, width / 4, height / 8, 80, 80);
            var rand = new Random(42); 
            for (int i = 0; i < 50; i++)
            {
                g.FillRectangle(Brushes.White, rand.Next(width), rand.Next(height / 2), 2, 2);
            }

            int step = 4; 
            for (int x = 0; x < width; x += step)
            {
                double cameraX = 2 * x / (double)width - 1;
                double rayDirX = p.DirX + p.PlaneX * cameraX;
                double rayDirY = p.DirY + p.PlaneY * cameraX;

                int mapX = (int)p.X;
                int mapY = (int)p.Y;

                double sideDistX, sideDistY;
                double deltaDistX = Math.Abs(1 / rayDirX);
                double deltaDistY = Math.Abs(1 / rayDirY);
                double perpWallDist;

                int stepX, stepY;
                bool hit = false;
                int side = 0;

                if (rayDirX < 0) { stepX = -1; sideDistX = (p.X - mapX) * deltaDistX; }
                else { stepX = 1; sideDistX = (mapX + 1.0 - p.X) * deltaDistX; }

                if (rayDirY < 0) { stepY = -1; sideDistY = (p.Y - mapY) * deltaDistY; }
                else { stepY = 1; sideDistY = (mapY + 1.0 - p.Y) * deltaDistY; }

                while (!hit)
                {
                    if (sideDistX < sideDistY)
                    {
                        sideDistX += deltaDistX;
                        mapX += stepX;
                        side = 0;
                    }
                    else
                    {
                        sideDistY += deltaDistY;
                        mapY += stepY;
                        side = 1;
                    }

                    if (mapX < 0 || mapX >= maze.Width || mapY < 0 || mapY >= maze.Height)
                    {
                        hit = true; 
                    }
                    else if (maze.Grid[mapX, mapY] > 0) 
                    {
                        hit = true;
                    }
                }

                if (side == 0) perpWallDist = (mapX - p.X + (1 - stepX) / 2) / rayDirX;
                else perpWallDist = (mapY - p.Y + (1 - stepY) / 2) / rayDirY;

                int lineHeight = (int)(height / perpWallDist);
                int drawStart = -lineHeight / 2 + height / 2;
                if (drawStart < 0) drawStart = 0;
                int drawEnd = lineHeight / 2 + height / 2;
                if (drawEnd >= height) drawEnd = height - 1;

                // CORREÇÃO CRÍTICA: Protege a leitura do array na hora de pintar a cor
                Pen currentPen;
                if (mapX < 0 || mapX >= maze.Width || mapY < 0 || mapY >= maze.Height)
                {
                    currentPen = Pens.Black; // Cor fora do mapa
                }
                else
                {
                    currentPen = maze.Grid[mapX, mapY] == 2 ? Pens.Gold : (side == 1 ? darkWallPen : wallPen);
                }
                
                g.FillRectangle(currentPen.Brush, x, drawStart, step, drawEnd - drawStart);
            }

            DrawMinimap(g, p, maze);
            DrawUI(g, timeRemaining);
        }

        private void DrawMinimap(Graphics g, Player p, MazeGenerator maze)
        {
            int mapScale = 6;
            int offsetX = width - (maze.Width * mapScale) - 20;
            int offsetY = height - (maze.Height * mapScale) - 20;

            for (int x = 0; x < maze.Width; x++)
            {
                for (int y = 0; y < maze.Height; y++)
                {
                    Brush b = maze.Grid[x, y] == 1 ? Brushes.Black : (maze.Grid[x, y] == 2 ? Brushes.Yellow : Brushes.LightGray);
                    g.FillRectangle(b, offsetX + x * mapScale, offsetY + y * mapScale, mapScale, mapScale);
                }
            }
            g.FillRectangle(Brushes.Red, offsetX + (float)p.X * mapScale - 2, offsetY + (float)p.Y * mapScale - 2, 4, 4);
        }

        private void DrawUI(Graphics g, double timeRemaining)
        {
            string timeText = $"Tempo: {Math.Max(0, timeRemaining):0.0}s";
            g.DrawString(timeText, uiFont, Brushes.White, 20, 20);
        }
    }
}