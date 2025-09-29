using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp5
{
    public class Move
    {
        public Button from { get; set; }
        public Button to { get; set; }

        public Move(Button from, Button to)
        {
            this.from = from;
            this.to = to;
        }
    }
}
