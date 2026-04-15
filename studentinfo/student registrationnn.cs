using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace studentinfo
{
    public partial class Student_Registrationnn : Form
    {
        private List<Student> students;
        private readonly string filePath = @"C:\Users\DELL\source\repos\studentinfo\students.json";

        public Student_Registrationnn()
        {
            InitializeComponent();
            students = new List<Student>();
            LoadStudents();
        }

        private void LoadStudents()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }

        private void SaveStudents()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(filePath, json);
        }
            private void Save_Click(object? sender, EventArgs e)
            {

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please select first name");
                return;
            }
                string firstName = textBox1.Text;
                string lastName = textBox2.Text;
                string middleInitial = textBox3.Text;
                string address = textBox4.Text;
                string course = textBox5.Text;
                string year = textBox6.Text;

                string? gender = comboBox1.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(gender))
                {
                    MessageBox.Show("Please select a gender.");
                    return;
                }

                DateTime birthdate = dateTimePicker1.Value;
                int age = DateTime.Now.Year - birthdate.Year;
                if (birthdate > DateTime.Now.AddYears(-age)) age--;
                if (age < 0) age = 0;

            Student student = new()
            {
                FirstName = firstName,
                LastName = lastName,
                MiddleInitial = middleInitial,
                Address = address,
                Course = course,
                Year = year,
                Gender = gender,
                BirthDate = birthdate,
                Age = age,
                image = """"""



                };

                students.Add(student);
                SaveStudents();
                MessageBox.Show("Student saved successfully!");
                ClearForm();

            }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }
    }
    };
            Student student = student;
            Student student = student1;;
            Student student1 = student