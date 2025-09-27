namespace VS26
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
           
        }

        private void start_Click(object sender, EventArgs e)
        {

            // Получаем число из NumericUpDown (гарантированно число!)
            double number = data.Value;
            double square = number * number;

            // Выводим результат в Label
            labelResult.Text = $"Квадрат числа {number} = {square:F2}";
        }

        }

        private void data_TextChanged(object sender, EventArgs e)
        {
            double Value;
        }

        private void res_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }
    }
}
