namespace DentalClinic
{
    partial class User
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(User));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label11 = new Label();
            pictureBox8 = new PictureBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            UpdateBt = new Button();
            DeleteBt = new Button();
            PasswordTb = new TextBox();
            PhoneTb = new TextBox();
            UnameTb = new TextBox();
            button1 = new Button();
            label15 = new Label();
            label14 = new Label();
            label10 = new Label();
            label9 = new Label();
            UserDGV = new Guna.UI2.WinForms.Guna2DataGridView();
            label16 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UserDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(pictureBox8);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 605);
            panel1.TabIndex = 13;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(85, 117);
            label11.Name = "label11";
            label11.Size = new Size(69, 25);
            label11.TabIndex = 19;
            label11.Text = "Doctor";
            label11.Click += D_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(6, 96);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(62, 46);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 18;
            pictureBox8.TabStop = false;
            pictureBox8.Click += D_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(85, 546);
            label8.Name = "label8";
            label8.Size = new Size(72, 25);
            label8.TabIndex = 3;
            label8.Text = "Logout";
            label8.Click += Out_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(85, 477);
            label7.Name = "label7";
            label7.Size = new Size(108, 25);
            label7.TabIndex = 3;
            label7.Text = "Dashboard";
            label7.Click += Db_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(85, 406);
            label6.Name = "label6";
            label6.Size = new Size(101, 25);
            label6.TabIndex = 3;
            label6.Text = "Treatment";
            label6.Click += T_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(85, 338);
            label5.Name = "label5";
            label5.Size = new Size(114, 25);
            label5.TabIndex = 3;
            label5.Text = "Prescription";
            label5.Click += Pr_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(85, 257);
            label4.Name = "label4";
            label4.Size = new Size(122, 25);
            label4.TabIndex = 3;
            label4.Text = "Appointment";
            label4.Click += A_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(85, 192);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 3;
            label3.Text = "Patient";
            label3.Click += P_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bookman Old Style", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(103, 50);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 2;
            label2.Text = "Users";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bookman Old Style", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(103, 12);
            label1.Name = "label1";
            label1.Size = new Size(158, 26);
            label1.TabIndex = 2;
            label1.Text = "Dental Clinic";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(3, 533);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(62, 38);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 1;
            pictureBox7.TabStop = false;
            pictureBox7.Click += Out_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(3, 463);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(65, 39);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            pictureBox6.Click += Db_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 171);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 46);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Click += P_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 392);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(65, 39);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            pictureBox5.Click += T_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(3, 324);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(65, 39);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            pictureBox4.Click += Pr_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 243);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(65, 39);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            pictureBox3.Click += A_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._1466976;
            pictureBox1.Location = new Point(-4, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(101, 67);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(UpdateBt);
            panel2.Controls.Add(DeleteBt);
            panel2.Controls.Add(PasswordTb);
            panel2.Controls.Add(PhoneTb);
            panel2.Controls.Add(UnameTb);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label10);
            panel2.Location = new Point(300, 65);
            panel2.Name = "panel2";
            panel2.Size = new Size(1155, 195);
            panel2.TabIndex = 15;
            // 
            // UpdateBt
            // 
            UpdateBt.BackColor = Color.FromArgb(0, 192, 0);
            UpdateBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            UpdateBt.ForeColor = SystemColors.ActiveCaptionText;
            UpdateBt.Location = new Point(652, 135);
            UpdateBt.Name = "UpdateBt";
            UpdateBt.Size = new Size(171, 42);
            UpdateBt.TabIndex = 10;
            UpdateBt.Text = "Edit";
            UpdateBt.UseVisualStyleBackColor = false;
            UpdateBt.Click += UpdateBt_Click;
            // 
            // DeleteBt
            // 
            DeleteBt.BackColor = Color.Red;
            DeleteBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DeleteBt.ForeColor = SystemColors.ActiveCaptionText;
            DeleteBt.Location = new Point(845, 135);
            DeleteBt.Name = "DeleteBt";
            DeleteBt.Size = new Size(171, 42);
            DeleteBt.TabIndex = 11;
            DeleteBt.Text = "Delete";
            DeleteBt.UseVisualStyleBackColor = false;
            DeleteBt.Click += DeleteBt_Click;
            // 
            // PasswordTb
            // 
            PasswordTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            PasswordTb.Location = new Point(723, 27);
            PasswordTb.Multiline = true;
            PasswordTb.Name = "PasswordTb";
            PasswordTb.Size = new Size(279, 36);
            PasswordTb.TabIndex = 7;
            // 
            // PhoneTb
            // 
            PhoneTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            PhoneTb.Location = new Point(149, 82);
            PhoneTb.Name = "PhoneTb";
            PhoneTb.Size = new Size(279, 36);
            PhoneTb.TabIndex = 7;
            // 
            // UnameTb
            // 
            UnameTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            UnameTb.Location = new Point(147, 27);
            UnameTb.Name = "UnameTb";
            UnameTb.Size = new Size(279, 36);
            UnameTb.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 255);
            button1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(439, 136);
            button1.Name = "button1";
            button1.Size = new Size(179, 41);
            button1.TabIndex = 6;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(594, 31);
            label15.Name = "label15";
            label15.Size = new Size(98, 25);
            label15.TabIndex = 3;
            label15.Text = "Password";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(20, 86);
            label14.Name = "label14";
            label14.Size = new Size(69, 25);
            label14.TabIndex = 3;
            label14.Text = "Phone";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(18, 31);
            label10.Name = "label10";
            label10.Size = new Size(102, 25);
            label10.TabIndex = 3;
            label10.Text = "Username";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bookman Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(128, 64, 0);
            label9.Location = new Point(311, 2);
            label9.Name = "label9";
            label9.Size = new Size(100, 36);
            label9.TabIndex = 14;
            label9.Text = "Users";
            // 
            // UserDGV
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            UserDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            UserDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            UserDGV.ColumnHeadersHeight = 25;
            UserDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            UserDGV.DefaultCellStyle = dataGridViewCellStyle3;
            UserDGV.GridColor = Color.FromArgb(231, 229, 255);
            UserDGV.Location = new Point(300, 359);
            UserDGV.Name = "UserDGV";
            UserDGV.RowHeadersVisible = false;
            UserDGV.RowHeadersWidth = 51;
            UserDGV.Size = new Size(1155, 196);
            UserDGV.TabIndex = 18;
            UserDGV.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            UserDGV.ThemeStyle.AlternatingRowsStyle.Font = null;
            UserDGV.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            UserDGV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            UserDGV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            UserDGV.ThemeStyle.BackColor = Color.White;
            UserDGV.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            UserDGV.ThemeStyle.HeaderStyle.BackColor = Color.Blue;
            UserDGV.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            UserDGV.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            UserDGV.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            UserDGV.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            UserDGV.ThemeStyle.HeaderStyle.Height = 25;
            UserDGV.ThemeStyle.ReadOnly = false;
            UserDGV.ThemeStyle.RowsStyle.BackColor = Color.White;
            UserDGV.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            UserDGV.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            UserDGV.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            UserDGV.ThemeStyle.RowsStyle.Height = 29;
            UserDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            UserDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            UserDGV.CellContentClick += UserDGV_CellContentClick;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(763, 259);
            label16.Name = "label16";
            label16.Size = new Size(96, 23);
            label16.TabIndex = 17;
            label16.Text = "Users List";
            // 
            // User
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1468, 605);
            Controls.Add(UserDGV);
            Controls.Add(label16);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(label9);
            FormBorderStyle = FormBorderStyle.None;
            Name = "User";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User";
            Load += User_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UserDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Panel panel2;
        private TextBox PasswordTb;
        private TextBox PhoneTb;
        private TextBox UnameTb;
        private Button button1;
        private Label label15;
        private Label label14;
        private Label label10;
        private Label label9;
        private Guna.UI2.WinForms.Guna2DataGridView UserDGV;
        private Button UpdateBt;
        private Button DeleteBt;
        private Label label16;
        private Label label11;
        private PictureBox pictureBox8;
    }
}