using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

namespace studentinfo
{
    public partial class StudentInformationn : Form
    {
        public object Label5 { get; private set; }
        public object Label8 { get; }
        public Image ImageList { get; }

        public StudentInformationn(Student selectedStudent)
        {
            InitializeComponent();
            if (selectedStudent != null)
            {

                label2.Text = $"Name: {selectedStudent.FirstName} {selectedStudent.LastName}";
                label3.Text = $"Age: {selectedStudent.Age}";
                label4.Text = $"Gender: {selectedStudent.Gender}";
                label6.Text = $"Course: {selectedStudent.Course}";
                label7.Text = $"Year: {selectedStudent.Year}";
                label5.Text = $"Address{selectedStudent.Address}";
                label8.Text = $"Birthdate:{selectedStudent.BirthDate}";
                if (selectedStudent.Image != null)
                {
                    using (var ms = new System.IO.MemoryStream((byte[])selectedStudent.Image))
                    {
                        ImageList = Image.FromStream(ms);
                    }
                }
            }


        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void student_informationn_Load(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        internal void showDialog()
        {
            throw new NotImplementedException();
        }
    }
}
