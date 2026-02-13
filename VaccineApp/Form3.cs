using System;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace VaccineApp
{
    public partial class Form3 : Form
    {
        private string _personalData;
        private int _age;

        public Form3(string personalData, int age)
        {
            InitializeComponent();
            _personalData = personalData;
            _age = age;
        }

        private void Form3_Load_1(object sender, EventArgs e)
        {
            if (_age >= 1 && _age <= 6)
            {
                radioButton1.Checked = true;
            }
            else if (_age >= 7 && _age <= 12)
            {
                radioButton2.Checked = true;
            }
            else if (_age >= 13 && _age <= 18)
            {
                radioButton3.Checked = true;
            }
            else
            {
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
            string chosenVaccine = "";

            if (radioButton1.Checked) chosenVaccine = radioButton1.Text;
            if (radioButton2.Checked) chosenVaccine = radioButton2.Text;
            if (radioButton3.Checked) chosenVaccine = radioButton3.Text;

            if (string.IsNullOrEmpty(chosenVaccine))
            {
                MessageBox.Show("Моля изберете ваксина (или проверете възрастта)!");
                return;
            }

            try
            {
                string finalLine = $"{_personalData}; {chosenVaccine}";

                string path = "VaccineData.txt";

                File.AppendAllText(path, finalLine + Environment.NewLine);

                MessageBox.Show("Данните са записани успешно!");
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при запис: " + ex.Message);
            }
        }
    }
}