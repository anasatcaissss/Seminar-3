using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Seminar_3
{
    public class ToggleButton: Button
    {
        bool toggled=false;
        public ToggleButton()
        {
            Width = 30;
            Height = 30;
            Click += ToggleButton_Click;
        }
        
        public ToggleButton (bool defaultValue)
        {
            Width = 30;
            Height = 30;
            Click += ToggleButton_Click;

            toggled = defaultValue;
        }


        private void ToggleButton_Click(object? sender, EventArgs e)
        {
            toggled=!toggled;

            if (toggled) {
                BackColor = Color.Fuchsia;
            }

            else { BackColor = Color.Green; }
        }
    }
}
