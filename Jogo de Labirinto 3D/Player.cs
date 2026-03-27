using System;

namespace Jogo_de_Labirinto_3D
{
    public class Player
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double DirX { get; set; }
        public double DirY { get; set; }
        public double PlaneX { get; set; }
        public double PlaneY { get; set; }

        private double moveSpeed = 0.1;
        private double rotSpeed = 0.08;

        public Player(double startX, double startY)
        {
            X = startX;
            Y = startY;
            DirX = -1.0; DirY = 0.0;
            PlaneX = 0.0; PlaneY = 0.66; // Campo de visão (FOV)
        }

        public void Move(int direction, int[,] map)
        {
            double newX = X + DirX * moveSpeed * direction;
            double newY = Y + DirY * moveSpeed * direction;

            int limitX = map.GetLength(0);
            int limitY = map.GetLength(1);

            if (newX >= 0 && newX < limitX && map[(int)newX, (int)Y] != 1) 
                X = newX;
                
            if (newY >= 0 && newY < limitY && map[(int)X, (int)newY] != 1) 
                Y = newY;
        }

        public void Rotate(int direction)
        {
            double rSpeed = rotSpeed * direction;
            double oldDirX = DirX;
            DirX = DirX * Math.Cos(rSpeed) - DirY * Math.Sin(rSpeed);
            DirY = oldDirX * Math.Sin(rSpeed) + DirY * Math.Cos(rSpeed);
            
            double oldPlaneX = PlaneX;
            PlaneX = PlaneX * Math.Cos(rSpeed) - PlaneY * Math.Sin(rSpeed);
            PlaneY = oldPlaneX * Math.Sin(rSpeed) + PlaneY * Math.Cos(rSpeed);
        }
    }
}