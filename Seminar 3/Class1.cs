using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seminar_3
{
    public class CounterButton: Button 
    {
        int counter = 0;
        public CounterButton()
        { 
            Width=150;
            Height=50;
            BackColor = Color.Fuchsia;


            Click += CounterButton_Click;
            //b
        }

        private void CounterButton_Click(object? sender, EventArgs e)
        { 
            counter++;
            if (counter == 6) counter = 1; 

            Text=string.Empty;

            for (int i = 0; i < counter; i++)
                Text += "\u2605";
        }

        //d
    }
}


