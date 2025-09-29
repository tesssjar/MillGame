using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace WinFormsApp5
{
    public partial class MenuForm : Form
    {
        public Menu menu;
        public static int GameMode;
        public MenuForm()
        {
            InitializeComponent();
            this.Text = "Mill";
            menu = new Menu(this);
            Init();
        }

        public void Init()
        {
            menu.CreateBoard();
        }
        public void PvMinMax(object sender, EventArgs e)
        {
            this.Hide();
            GameMode = 1;
            var form2 = new Form1();
            form2.Closed += (s, args) => this.Close();
                     
            form2.Show();
        }

        public void PvAlf(object sender, EventArgs e)
        {
            this.Hide();
            GameMode = 2;
            var form2 = new Form1();
            form2.Closed += (s, args) => this.Close();
            
            form2.Show();

        }

        public void MinVAlf(object sender, EventArgs e)
        { 
            this.Hide();
            GameMode = 3;
            var form2 = new Form1();
            form2.Closed += (s, args) => this.Close();
            
            form2.Show();
        }
    }
}
