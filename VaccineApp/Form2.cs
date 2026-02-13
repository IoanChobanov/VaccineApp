using System;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace VaccineApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }


        private void textBox3_Leave(object sender, EventArgs e)
        {
            string egn = textBox3.Text;

            if (egn.Length != 10 || !Regex.IsMatch(egn, @"^\d+$"))
            {
                return;
            }

            ParseEGN(egn);
        }

        private void ParseEGN(string egn)
        {
            try
            {
                int yy = int.Parse(egn.Substring(0, 2));
                int mm = int.Parse(egn.Substring(2, 2));
                int dd = int.Parse(egn.Substring(4, 2));

                int year = 0;
                int month = 0;

                if (mm >= 1 && mm <= 12) 
                {
                    year = 1900 + yy;
                    month = mm;
                }
                else if (mm >= 41 && mm <= 52) 
                {
                    year = 2000 + yy;
                    month = mm - 40;
                }
                else
                {
                    MessageBox.Show("Невалиден месец в ЕГН!");
                    return;
                }

                DateTime birthDate = new DateTime(year, month, dd);
                dateTimePicker1.Value = birthDate;

                int age = DateTime.Now.Year - birthDate.Year;
                if (DateTime.Now < birthDate.AddYears(age)) age--; 
                textBox4.Text = age.ToString();

                int genderDigit = int.Parse(egn.Substring(8, 1));
                if (genderDigit % 2 == 0)
                {
                    radioButton1.Checked = true; 
                }
                else
                {
                    radioButton2.Checked = true; 
                }
            }
            catch
            {
                MessageBox.Show("Невалидна дата в ЕГН!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(textBox1.Text, @"^[А-Я][а-я]+$"))
            {
                MessageBox.Show("Името трябва да е на кирилица, с главна първа буква и малки останали.");
                return;
            }

            if (!Regex.IsMatch(textBox2.Text, @"^[А-Я][а-я]+$"))
            {
                MessageBox.Show("Фамилията трябва да е на кирилица, с главна първа буква и малки останали.");
                return;
            }

            if (textBox3.Text.Length != 10 || !Regex.IsMatch(textBox3.Text, @"^\d+$"))
            {
                MessageBox.Show("ЕГН трябва да съдържа точно 10 цифри.");
                return;
            }

            if (string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Моля въведете валидно ЕГН, за да се изчислят годините.");
                return;
            }

            string personalInfo = $"{textBox1.Text}; {textBox2.Text}; {textBox3.Text}; {textBox4.Text}; {dateTimePicker1.Value.ToShortDateString()}; {(radioButton1.Checked ? "Male" : "Female")}";
            int age = int.Parse(textBox4.Text);

            MessageBox.Show("Данните са валидни! Преминаване към Ваксини.");

            Form3 vaccinesForm = new Form3(personalInfo, age);
            this.Hide();
            vaccinesForm.ShowDialog();
            this.Close();
        }
    }
}
