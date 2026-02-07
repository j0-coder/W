namespace W
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double numOne, numTwo, numThree, numFour, numFive;
            double.TryParse(textBox1.Text, out numOne);
            double.TryParse(textBox2.Text, out numTwo);
            double.TryParse(textBox3.Text, out numThree);
            double.TryParse(textBox4.Text, out numFour);
            double.TryParse(textBox5.Text, out numFive);

            Math.Abs(numOne);
            Math.Abs(numTwo);
            Math.Abs(numThree);
            Math.Abs(numFour);
            Math.Abs(numFive);
            double highestValue = Math.Max(Math.Max(Math.Max(Math.Max(numOne,numTwo), numThree), numFour), numFive);
            double lowestValue = Math.Min(Math.Min(Math.Min(Math.Min(numOne, numTwo), numThree), numFour), numFive);

            MessageBox.Show($"Absolute Values: {numOne}, {numTwo}, {numThree}, {numFour}, {numFive}" +
                $"\nSquare Roots: {Math.Round(Math.Sqrt(numOne), 2)}, {Math.Round(Math.Sqrt(numTwo), 2)}, {Math.Round(Math.Sqrt(numThree), 2)}, {Math.Round(Math.Sqrt(numFour), 2)}, {Math.Round(Math.Sqrt(numFive), 2)}" +
                $"\nFloor Divisions: {(Math.Floor(numOne))}, {Math.Floor(numTwo)}, {Math.Floor(numThree)}, {Math.Floor(numFour)}, {Math.Floor(numFive)}"+
                $"\nThe highest value is {highestValue}, while {lowestValue} is the lowest.");
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }
    }
}
