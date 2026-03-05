using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeGame
{
    public class SnakeSegment : PictureBox
    {
        public SnakeSegment() { 
            Width = 20; 
            Height = 20;
            BackColor = Color.Fuchsia;
        }


    public SnakeSegment (int step)
        {
            Width = 20;
            Height = 20;

            if (step%2==0)
            {
                BackColor = Color.YellowGreen;

            }
            else 
            {
                BackColor = Color.Fuchsia;
            }
        }


    }
}
