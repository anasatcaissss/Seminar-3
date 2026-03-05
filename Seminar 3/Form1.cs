namespace Seminar_3
{
    public partial class Form1 : Form
    {
        Random rnd= new Random();

        public Form1()
        {
            InitializeComponent();
            CounterButton cb= new CounterButton();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //for (int row = 0; row < 10; row++) 
            //{
            //    for (int col = 0; col < 10; col++)
            //    {
            //        ToggleButton t = new (false);
            //        t.Left = col*t.Width;
            //        t.Top = row*t.Height;

            //        Controls.Add(t);

            //    }
            //}
        

        }


        //not working
        private void timer1_Tick (object sender, EventArgs e)
            { timer1.Enabled = true;

            Label label= new Label();

            label.Text= "★";
            label.AutoSize=true;

            label.Top=rnd.Next (ClientRectangle.Height);
            label.Left=rnd.Next (ClientRectangle.Width);

            Controls.Add(label);

            foreach (Label item in Controls)
            {
                item.Top++;
            }




        }
    }

}