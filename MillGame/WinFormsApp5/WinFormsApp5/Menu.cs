using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp5
{
    public class Menu
    {

        private MenuForm form;

        public Menu(MenuForm form)
        {
            this.form = form;
        }

        public void CreateBoard()
        {
            form.Width = 700;
            form.Height = 700;
            Button button = new Button();
            button.Location = new Point(300, 100);
            Button button2 = new Button();
            button2.Location = new Point(300, 300);
            Button button3 = new Button();
            button3.Location = new Point(300, 500);
            button.Text = "Player vs MiniMax";
            button2.Text = "Player vs AlphaBeta";
            button3.Text = "MiniMax vs AlphaBeta";
            button.Size = new Size(100, 50);
            button2.Size = new Size(100, 50);
            button3.Size = new Size(100, 50);
            button.Click += form.PvMinMax;
            button2.Click += form.PvAlf;
            button3.Click += form.MinVAlf;
            form.Controls.Add(button);
            form.Controls.Add(button2);
            form.Controls.Add(button3);
        }
    }
}
