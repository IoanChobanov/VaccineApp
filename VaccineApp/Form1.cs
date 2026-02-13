using System.Text.RegularExpressions;
namespace VaccineApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username.Length < 5 || username.Length > 10)
            {
                MessageBox.Show("Потребителското име трябва да е между 5 и 10 символа.");
                return;
            }

            if (!Regex.IsMatch(username, @"^[A-Z][A-Z1-5]*$"))
            {
                MessageBox.Show("Потребителското име трябва да започва с буква, да съдържа само главни латински букви и цифри от 1 до 5.");
                return;
            }

            if (password.Length < 5 || password.Length > 8)
            {
                MessageBox.Show("Паролата трябва да е между 5 и 8 символа.");
                return;
            }

            MessageBox.Show("Успешен вход!");
            Form2 personalDataForm = new Form2();
            this.Hide(); 
            personalDataForm.ShowDialog();
            this.Close();
        }
    }
}
