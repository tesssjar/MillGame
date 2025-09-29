using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp5
{
    public class GameBoard
    {
        const int cellSize = 50;
        public static int[,] grid = { { 0, 3 }, { 0, 6 }, { 1, 3 }, { 1, 5 }, { 2, 3 }, { 2, 4 }, { 3, 4 }, { 3, 5 }, { 3, 6 } };
        private Form1 form;
        public GameBoard(Form1 form)
        {
            this.form = form;
        }

        public void CreateBoard()
        {
            if (MenuForm.GameMode == 3) {
                form.Width = 900;
                form.Height = 700;
                Button button = new Button();
                button.Click += form.MakeAiMove;
                button.Location = new Point(750,100);
                button.Size = new Size(100, 50);
                button.Text = "Make next move";
                button.Tag = 3;
                form.Controls.Add(button);
            } else { 
                form.Width = 700;
                form.Height = 700; 
            }
            for (int i = 0; i < grid.Length / 2; i++)
            {
                Button button = new Button();
                button.Location = new Point(grid[i, 0] * 100, grid[i, 1] * 100);
                Button button2 = new Button();
                button2.Location = new Point(grid[i, 1] * 100, grid[i, 0] * 100);
                button.Size = new Size(cellSize, cellSize);
                button2.Size = new Size(cellSize, cellSize);
                button.Click += form.onPress;
                button2.Click += form.onPress;
                form.Controls.Add(button);
                form.Controls.Add(button2);
            }
            for (int i = 0; i < 7; i++)
            {
                if (i != 3)
                {
                    Button button = new Button();
                    button.Location = new Point(i * 100, i * 100);
                    button.Size = new Size(cellSize, cellSize);
                    button.Click += form.onPress;
                    form.Controls.Add(button);
                }
            }
        }
    }
}
