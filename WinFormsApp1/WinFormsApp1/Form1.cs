namespace WinFormsApp1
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(inputBox.Text, out int number) && number > 1)
            {
                bool isPrime = true;
                for (int i = 2; i * i <= number; i++)
                {
                    if (number % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                Label1.Text = isPrime ? "Простое" : "Составное";
            }
            else
            {
                Label2.Text = "Введите число > 1.";
            }
        }
    }
}
