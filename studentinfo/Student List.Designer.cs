namespace studentinfo
{
    partial class Student_List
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
            DataGridView1RowCllection = new DataGridView();
            FirstName = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            Course = new DataGridViewTextBoxColumn();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)DataGridView1RowCllection).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            DataGridView1RowCllection.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView1RowCllection.Columns.AddRange(new DataGridViewColumn[] { FirstName, LastName, Course });
            DataGridView1RowCllection.Location = new Point(253, 107);
            DataGridView1RowCllection.Name = "dataGridView1";
            DataGridView1RowCllection.Size = new Size(345, 253);
            DataGridView1RowCllection.TabIndex = 1;
            DataGridView1RowCllection.CellContentClick += dataGridView1_CellContentClick;
            DataGridView1RowCllection.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // FirstName
            // 
            FirstName.HeaderText = "First Name";
            FirstName.Name = "FirstName";
            // 
            // LastName
            // 
            LastName.HeaderText = "Last Name";
            LastName.Name = "LastName";
            // 
            // Course
            // 
            Course.HeaderText = "Course";
            Course.Name = "Course";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 35.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(253, 29);
            label1.Name = "label1";
            label1.Size = new Size(325, 55);
            label1.TabIndex = 2;
            label1.Text = "STUDENT LIST";
            label1.Click += label1_Click;
            // 
            // Student_List
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(DataGridView1RowCllection);
            Name = "Student_List";
            Text = "Student_List";
            Load += Student_List_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridView1RowCllection).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DataGridView1RowCllection;
        private Label label1;
        private DataGridViewTextBoxColumn FirstName;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewTextBoxColumn Course;
    }
}