using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace studentinfo
{
    public partial class Student_List : Form
    {
        private object datagridview1;

        public object DataGridView1 { get; private set; }
        public object Cells { get; private set; }

        public Student_List()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex >= 0)
                {
                    Student selectedStudent = DataGridView1RowCllection.Rows[e.RowIndex].DataBoundItem as Student;

                    if (selectedStudent != null)
                    {
                        StudentInformationn infoForm = new studentinformationn(selectedStudent);
                        infoForm.ShowDialog();
                    }

                }
            }

        }
        private void StudentList_Load(object sender, EventArgs e)
        {

            DataGridView1RowCllection.AutoGenerateColumns = false;


            DataGridView1RowCllection.DataSource = null;
            DataGridView1RowCllection.DataSource = Form1.Student_List;


            DataGridView1RowCllection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView1RowCllection.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridView1RowCllection.ReadOnly = true;


        }

        private void Student_List_Load(object sender, EventArgs e)
        {
            foreach (var student in Form1.Student)
            {
                DataGridView1RowCllection.Rows.Add( FirstName,LastName, Course);
            }

        }
        private void DataGridView_CellcontentClick(object sender, DataColumnChangeEventArgs e)
        {


            {
                Student FirstName = (student)DataGridView1.Rows[e.RowIndex].Cell["FirstName"].Value;
                StudentInformationn studentForm = new StudentInformationn(FirstName);

                studentForm.ShowDialog();
                this.Close();
            }
        }
    }
}


