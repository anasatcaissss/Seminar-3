namespace SnakeGame
{
    public partial class Form1 : Form
    {

        int SpeedHorizontal = 1; //-1, 0 or 1
        int SpeedVertical = 0;

        int headTop = 100;
        int headLeft = 100;

        int stepcounter=0;

        int snakeLenght=5;

        List <SnakeSegment> Snake= new List<SnakeSegment>();



        Random rnd=new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            stepcounter++;
            headTop += SpeedVertical * 20;
            headLeft += SpeedHorizontal * 20;

            SnakeSegment newHead = new SnakeSegment(stepcounter);
            newHead.Top = headTop;
            newHead.Left = headLeft;

            //collision check 
            foreach (SnakeSegment s in Snake)
            {
                if (s.Left==headLeft && s.Top==headTop)
                {

                    timer1.Enabled = false; 
                }
            }

            Snake.Add(newHead);
            Controls.Add(newHead);

            //tail cut 

            if (Snake.Count>snakeLenght)
            {
                SnakeSegment segmentToBeRemoved = Snake.First();
                Snake.Remove(segmentToBeRemoved);
                Controls.Remove(segmentToBeRemoved);
                //Controls.RemoveAt(0);
            }

            //Grow 
            if (stepcounter%10==0) {    
                snakeLenght++;
            }

            //Apples
            SnakeSegment apple = new SnakeSegment(stepcounter);
            apple.BackColor= Color.Red;

            apple.Top=rnd.Next(ClientRectangle.Height/20)*20;

            apple.Left=rnd.Next(ClientRectangle.Width/20)*20;   

            Controls.Add(apple);





        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Up)
            {
                SpeedVertical=-1;
                SpeedHorizontal=0;
            }
            if (e.KeyCode == Keys.Down)
            {
                SpeedVertical = 1;
                SpeedHorizontal = 0;
            }

            if (e.KeyCode == Keys.Left)
            {
                SpeedVertical = 0;
                SpeedHorizontal = -1;
            }
            if (e.KeyCode == Keys.Right)
            {
                SpeedVertical = 0;
                SpeedHorizontal = 1;
            }
        }
    }
}
