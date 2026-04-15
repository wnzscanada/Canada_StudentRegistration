namespace studentinfo
{
    partial class StudentInformationn
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button2 = new Button();
            label8 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox5 = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Location = new Point(12, 102);
            button1.Name = "button1";
            button1.Size = new Size(140, 128);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 35.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(155, 10);
            label1.Name = "label1";
            label1.Size = new Size(537, 55);
            label1.TabIndex = 1;
            label1.Text = "STUDENT INFORMATION";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(180, 121);
            label2.Name = "label2";
            label2.Size = new Size(48, 19);
            label2.TabIndex = 2;
            label2.Text = "Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(184, 158);
            label3.Name = "label3";
            label3.Size = new Size(36, 19);
            label3.TabIndex = 3;
            label3.Text = "Age:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 194);
            label4.Name = "label4";
            label4.Size = new Size(57, 19);
            label4.TabIndex = 4;
            label4.Text = "Gender:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(105, 363);
            label5.Name = "label5";
            label5.Size = new Size(61, 19);
            label5.TabIndex = 5;
            label5.Text = "Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(531, 124);
            label6.Name = "label6";
            label6.Size = new Size(55, 19);
            label6.TabIndex = 6;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(548, 160);
            label7.Name = "label7";
            label7.Size = new Size(38, 19);
            label7.TabIndex = 7;
            label7.Text = "Year:";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.Location = new Point(681, 452);
            button2.Name = "button2";
            button2.Size = new Size(75, 26);
            button2.TabIndex = 8;
            button2.Text = "Edit";
            button2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(105, 318);
            label8.Name = "label8";
            label8.Size = new Size(68, 19);
            label8.TabIndex = 9;
            label8.Text = "Birthdate:";
            label8.Click += label8_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(228, 118);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(165, 25);
            textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(228, 154);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(165, 25);
            textBox2.TabIndex = 11;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(228, 191);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(165, 25);
            textBox3.TabIndex = 12;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(196, 360);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(123, 25);
            textBox4.TabIndex = 13;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(592, 124);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(132, 25);
            textBox6.TabIndex = 15;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(592, 155);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(132, 25);
            textBox7.TabIndex = 16;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(196, 312);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(123, 25);
            textBox5.TabIndex = 17;
            // 
            // StudentInformationn
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(800, 510);
            Controls.Add(textBox5);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label8);
            Controls.Add(button2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.Black;
            Name = "StudentInformationn";
            Text = "student_informationn";
            Load += student_informationn_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button2;
        private Label label8;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox5;
    }
}