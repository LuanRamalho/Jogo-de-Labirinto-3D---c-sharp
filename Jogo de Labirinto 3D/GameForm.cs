using System;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Jogo_de_Labirinto_3D
{
    public class GameForm : Form
    {
        private System.Windows.Forms.Timer gameLoop;
        private MazeGenerator maze;
        private Player player;
        private Raycaster raycaster;

        private bool keyUp, keyDown, keyLeft, keyRight;
        private double timeRemaining = 90.0;
        private bool isGameOver = false;
        private bool isVictory = false;

        public GameForm()
        {
            this.Text = "Maze 3D";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;

            int mazeSize = 21;
            maze = new MazeGenerator(mazeSize, mazeSize); // Apenas UMA chamada
            player = new Player(1.5, 1.5);

            this.KeyDown += Form_KeyDown;
            this.KeyUp += Form_KeyUp;
            this.Paint += Form_Paint;

            gameLoop = new Timer();
            gameLoop.Interval = 1000 / 30; 
            gameLoop.Tick += GameStep;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            raycaster = new Raycaster(this.ClientSize.Width, this.ClientSize.Height);
            gameLoop.Start(); // O jogo só começa quando a tela carrega totalmente
        }

        private void GameStep(object? sender, EventArgs e)
        {
            if (isGameOver || isVictory) return;

            timeRemaining -= gameLoop.Interval / 1000.0;

            if (timeRemaining <= 0)
            {
                isGameOver = true;
                this.Invalidate();
                return;
            }

            if (keyUp) player.Move(1, maze.Grid);
            if (keyDown) player.Move(-1, maze.Grid);
            if (keyLeft) player.Rotate(1);
            if (keyRight) player.Rotate(-1);

            if (maze.Grid[(int)player.X, (int)player.Y] == 2)
            {
                isVictory = true;
            }

            this.Invalidate(); 
        }

        private void Form_Paint(object? sender, PaintEventArgs e)
        {
            if (raycaster == null) return;

            if (isGameOver)
            {
                e.Graphics.Clear(Color.Black);
                DrawCenteredText(e.Graphics, "GAME OVER\nO tempo acabou!", Color.Red);
                return;
            }

            if (isVictory)
            {
                e.Graphics.Clear(Color.Black);
                DrawCenteredText(e.Graphics, "VITÓRIA!\nVocê escapou do labirinto!", Color.LimeGreen);
                return;
            }

            raycaster.Render(e.Graphics, player, maze, timeRemaining);
        }

        private void DrawCenteredText(Graphics g, string text, Color color)
        {
            using (Font f = new Font("Consolas", 36, FontStyle.Bold))
            {
                SizeF size = g.MeasureString(text, f);
                g.DrawString(text, f, new SolidBrush(color), 
                    (this.ClientSize.Width - size.Width) / 2, 
                    (this.ClientSize.Height - size.Height) / 2);
            }
        }

        private void Form_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) keyUp = true;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) keyDown = true;
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) keyLeft = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) keyRight = true;
            if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        private void Form_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) keyUp = false;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) keyDown = false;
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) keyLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) keyRight = false;
        }
    }
}