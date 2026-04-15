namespace studentinfo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label10 = new Label();
            label3 = new Label();
            button2 = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 35.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(261, 20);
            label4.Name = "label4";
            label4.Size = new Size(294, 62);
            label4.TabIndex = 16;
            label4.Text = "MAIN MENU";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.Location = new Point(537, 296);
            label10.Name = "label10";
            label10.Size = new Size(106, 20);
            label10.TabIndex = 15;
            label10.Text = "STUDENT LIST";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(215, 300);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 14;
            label3.Text = "ADD STUDENT";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 192, 255);
            button2.Font = new Font("Segoe UI", 25F);
            button2.Location = new Point(482, 109);
            button2.Name = "button2";
            button2.Size = new Size(198, 172);
            button2.TabIndex = 13;
            button2.Text = "=";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 255);
            button1.Font = new Font("Cambria", 24.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(161, 109);
            button1.Name = "button1";
            button1.Size = new Size(200, 172);
            button1.TabIndex = 12;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(800, 420);
            Controls.Add(label4);
            Controls.Add(label10);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Cambria", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label10;
        private Label label3;
        private Button button2;
        private Button button1;
    }
}
