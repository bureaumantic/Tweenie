namespace Tweenie
{
    public partial class Form1 : Form
    {
        int waitTimer = 0;
        
        public Form1()
        {
            InitializeComponent();

            looper();
        }

        public async void looper()
        {
            while (true)
            {
                await Task.Delay(1000);
                if (waitTimer > 0)
                {
                    waitTimer--;
                }
                if (waitTimer <= 0)
                {
                    waitTimer = 0;
                    Calculate.Text = "Math!";
                }
            }
        }


        private void Increase_CheckedChanged(object sender, EventArgs e)
        {
            Decrease.Checked = !Increase.Checked;
        }

        private void Decrease_CheckedChanged(object sender, EventArgs e)
        {
            Increase.Checked = !Decrease.Checked;
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            // init
            int numKeyframes = 0;
            double start = 0;
            double inc = 0;
            double factor = 0;
            bool increase = Increase.Checked;

            Int32.TryParse(numKeyframesEntry.Text, out numKeyframes);
            Double.TryParse(StartEntry.Text, out start);
            Double.TryParse(FirstIncEntry.Text, out inc);
            Double.TryParse(FactorEntry.Text, out factor);

            // do the math
            double[] arr = new double[numKeyframes];
            arr[0] = start;
            for (int i = 1; i < numKeyframes; i++)
            {
                if (increase)
                {
                    arr[i] = arr[i - 1] + inc;
                }
                else
                {
                    arr[i] = arr[i - 1] - inc;
                }
                inc *= factor;
            }

            // put it in text form
            string output = "";
            for (int i = 0; i < numKeyframes; i++)
            {
                output += Math.Round(arr[i], 3).ToString() + "\r\n";
            }
            Output.Text = output;

            // fun!
            Calculate.Text = "Presto!";
            waitTimer = 3;
        }
    }
}
