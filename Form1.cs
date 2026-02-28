using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string lastName = LastName.Text;
            string firstName = FirstName.Text;
            string middleName = MiddleName.Text;


            string gender = radioButton1.Checked ? "Male" : "Female";


            string dateOfBirth = $"{comboBox1.SelectedItem}/{comboBox2.SelectedItem}/{comboBox3.SelectedItem}";


            string message =
                $"Student name: {firstName} {middleName} {lastName}\n" +
                $"Gender: {gender}\n" +
                $"Date of birth: {dateOfBirth}";

            MessageBox.Show(message, "Student Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }





        private void Form1_Load_1(object sender, EventArgs e)
        {
            for (int day = 1; day <= 31; day++)
            {
                comboBox1.Items.Add(day);
            }


            for (int month = 1; month <= 12; month++)
            {
                comboBox2.Items.Add(month);
            }


            for (int year = 19; year <= DateTime.Now.Year; year++)
            {
                comboBox3.Items.Add(year);
            }
        }

     
    }
}

