namespace DentalClinic
{
    partial class Doctor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Doctor));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            SearchTb = new TextBox();
            UserPb = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            panel1 = new Panel();
            label8 = new Label();
            label7 = new Label();
            UserLb = new Label();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            pictureBox5 = new PictureBox();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            label9 = new Label();
            GenCb = new ComboBox();
            AddressTb = new TextBox();
            UpdateBt = new Button();
            DeleteBt = new Button();
            panel2 = new Panel();
            ClassCb = new ComboBox();
            DocPhoneTb = new TextBox();
            DocNameTb = new TextBox();
            SaveBt = new Button();
            label15 = new Label();
            DOBDate = new DateTimePicker();
            label11 = new Label();
            label13 = new Label();
            label14 = new Label();
            label12 = new Label();
            label10 = new Label();
            label16 = new Label();
            DoctorDGV = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)UserPb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorDGV).BeginInit();
            SuspendLayout();
            // 
            // SearchTb
            // 
            SearchTb.BackColor = Color.Gainsboro;
            SearchTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SearchTb.Location = new Point(804, 354);
            SearchTb.Name = "SearchTb";
            SearchTb.Size = new Size(279, 36);
            SearchTb.TabIndex = 21;
            SearchTb.TextChanged += SearchTb_TextChanged;
            // 
            // UserPb
            // 
            UserPb.Image = (Image)resources.GetObject("UserPb.Image");
            UserPb.Location = new Point(3, 460);
            UserPb.Name = "UserPb";
            UserPb.Size = new Size(65, 39);
            UserPb.SizeMode = PictureBoxSizeMode.Zoom;
            UserPb.TabIndex = 13;
            UserPb.TabStop = false;
            UserPb.Click += U_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(6, 392);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(65, 39);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 6;
            pictureBox6.TabStop = false;
            pictureBox6.Click += Db_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(6, 533);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(62, 38);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 4;
            pictureBox7.TabStop = false;
            pictureBox7.Click += Out_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(UserPb);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(UserLb);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 600);
            panel1.TabIndex = 17;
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
            label7.Location = new Point(85, 402);
            label7.Name = "label7";
            label7.Size = new Size(108, 25);
            label7.TabIndex = 3;
            label7.Text = "Dashboard";
            label7.Click += Db_Click;
            // 
            // UserLb
            // 
            UserLb.AutoSize = true;
            UserLb.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserLb.Location = new Point(85, 474);
            UserLb.Name = "UserLb";
            UserLb.Size = new Size(63, 25);
            UserLb.TabIndex = 3;
            UserLb.Text = "Users";
            UserLb.Click += U_Click;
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
            label4.Size = new Size(101, 25);
            label4.TabIndex = 3;
            label4.Text = "Treatment";
            label4.Click += T_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(85, 113);
            label6.Name = "label6";
            label6.Size = new Size(72, 25);
            label6.TabIndex = 3;
            label6.Text = "Patient";
            label6.Click += P_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(85, 180);
            label3.Name = "label3";
            label3.Size = new Size(122, 25);
            label3.TabIndex = 3;
            label3.Text = "Appointment";
            label3.Click += A_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bookman Old Style", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(103, 50);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Doctor";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 106);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(62, 46);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            pictureBox5.Click += P_Click;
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
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 180);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 46);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Click += A_Click;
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
            pictureBox3.Location = new Point(0, 257);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(65, 39);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            pictureBox3.Click += T_Click;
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
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bookman Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(128, 64, 0);
            label9.Location = new Point(331, 12);
            label9.Name = "label9";
            label9.Size = new Size(121, 36);
            label9.TabIndex = 18;
            label9.Text = "Doctor";
            // 
            // GenCb
            // 
            GenCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            GenCb.FormattingEnabled = true;
            GenCb.Items.AddRange(new object[] { "Male", "Female" });
            GenCb.Location = new Point(713, 84);
            GenCb.Name = "GenCb";
            GenCb.Size = new Size(277, 35);
            GenCb.TabIndex = 8;
            // 
            // AddressTb
            // 
            AddressTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            AddressTb.Location = new Point(149, 151);
            AddressTb.Multiline = true;
            AddressTb.Name = "AddressTb";
            AddressTb.Size = new Size(279, 65);
            AddressTb.TabIndex = 7;
            // 
            // UpdateBt
            // 
            UpdateBt.BackColor = Color.FromArgb(0, 192, 0);
            UpdateBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            UpdateBt.ForeColor = SystemColors.ActiveCaptionText;
            UpdateBt.Location = new Point(665, 237);
            UpdateBt.Name = "UpdateBt";
            UpdateBt.Size = new Size(171, 33);
            UpdateBt.TabIndex = 6;
            UpdateBt.Text = "Edit";
            UpdateBt.UseVisualStyleBackColor = false;
            UpdateBt.Click += UpdateBt_Click;
            // 
            // DeleteBt
            // 
            DeleteBt.BackColor = Color.Red;
            DeleteBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DeleteBt.ForeColor = SystemColors.ActiveCaptionText;
            DeleteBt.Location = new Point(858, 237);
            DeleteBt.Name = "DeleteBt";
            DeleteBt.Size = new Size(171, 33);
            DeleteBt.TabIndex = 6;
            DeleteBt.Text = "Delete";
            DeleteBt.UseVisualStyleBackColor = false;
            DeleteBt.Click += DeleteBt_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(ClassCb);
            panel2.Controls.Add(GenCb);
            panel2.Controls.Add(AddressTb);
            panel2.Controls.Add(DocPhoneTb);
            panel2.Controls.Add(DocNameTb);
            panel2.Controls.Add(UpdateBt);
            panel2.Controls.Add(DeleteBt);
            panel2.Controls.Add(SaveBt);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(DOBDate);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label10);
            panel2.Location = new Point(320, 75);
            panel2.Name = "panel2";
            panel2.Size = new Size(1155, 273);
            panel2.TabIndex = 19;
            // 
            // ClassCb
            // 
            ClassCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            ClassCb.FormattingEnabled = true;
            ClassCb.Items.AddRange(new object[] { "A", "B", "C" });
            ClassCb.Location = new Point(713, 155);
            ClassCb.Name = "ClassCb";
            ClassCb.Size = new Size(277, 35);
            ClassCb.TabIndex = 8;
            // 
            // DocPhoneTb
            // 
            DocPhoneTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DocPhoneTb.Location = new Point(149, 82);
            DocPhoneTb.Name = "DocPhoneTb";
            DocPhoneTb.Size = new Size(279, 36);
            DocPhoneTb.TabIndex = 7;
            // 
            // DocNameTb
            // 
            DocNameTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DocNameTb.Location = new Point(147, 27);
            DocNameTb.Name = "DocNameTb";
            DocNameTb.Size = new Size(279, 36);
            DocNameTb.TabIndex = 7;
            // 
            // SaveBt
            // 
            SaveBt.BackColor = Color.FromArgb(128, 255, 255);
            SaveBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SaveBt.ForeColor = SystemColors.ActiveCaptionText;
            SaveBt.Location = new Point(472, 237);
            SaveBt.Name = "SaveBt";
            SaveBt.Size = new Size(171, 33);
            SaveBt.TabIndex = 6;
            SaveBt.Text = "Save";
            SaveBt.UseVisualStyleBackColor = false;
            SaveBt.Click += SaveBt_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(607, 160);
            label15.Name = "label15";
            label15.Size = new Size(62, 25);
            label15.TabIndex = 3;
            label15.Text = "Class";
            // 
            // DOBDate
            // 
            DOBDate.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            DOBDate.Location = new Point(713, 25);
            DOBDate.Name = "DOBDate";
            DOBDate.Size = new Size(387, 32);
            DOBDate.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(20, 155);
            label11.Name = "label11";
            label11.Size = new Size(85, 25);
            label11.TabIndex = 3;
            label11.Text = "Address";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(592, 84);
            label13.Name = "label13";
            label13.Size = new Size(77, 25);
            label13.TabIndex = 3;
            label13.Text = "Gender";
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
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(532, 33);
            label12.Name = "label12";
            label12.Size = new Size(118, 25);
            label12.TabIndex = 3;
            label12.Text = "Date of Birth";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(18, 31);
            label10.Name = "label10";
            label10.Size = new Size(64, 25);
            label10.TabIndex = 3;
            label10.Text = "Name";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(706, 359);
            label16.Name = "label16";
            label16.Size = new Size(75, 23);
            label16.TabIndex = 22;
            label16.Text = "Search:";
            // 
            // DoctorDGV
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            DoctorDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DoctorDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DoctorDGV.ColumnHeadersHeight = 25;
            DoctorDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DoctorDGV.DefaultCellStyle = dataGridViewCellStyle3;
            DoctorDGV.GridColor = Color.FromArgb(231, 229, 255);
            DoctorDGV.Location = new Point(320, 392);
            DoctorDGV.Name = "DoctorDGV";
            DoctorDGV.RowHeadersVisible = false;
            DoctorDGV.RowHeadersWidth = 51;
            DoctorDGV.Size = new Size(1155, 196);
            DoctorDGV.TabIndex = 20;
            DoctorDGV.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DoctorDGV.ThemeStyle.AlternatingRowsStyle.Font = null;
            DoctorDGV.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            DoctorDGV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            DoctorDGV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            DoctorDGV.ThemeStyle.BackColor = Color.White;
            DoctorDGV.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            DoctorDGV.ThemeStyle.HeaderStyle.BackColor = Color.Blue;
            DoctorDGV.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            DoctorDGV.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            DoctorDGV.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            DoctorDGV.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            DoctorDGV.ThemeStyle.HeaderStyle.Height = 25;
            DoctorDGV.ThemeStyle.ReadOnly = false;
            DoctorDGV.ThemeStyle.RowsStyle.BackColor = Color.White;
            DoctorDGV.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DoctorDGV.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            DoctorDGV.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            DoctorDGV.ThemeStyle.RowsStyle.Height = 29;
            DoctorDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            DoctorDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            DoctorDGV.CellContentClick += DoctorDGV_CellContentClick;
            DoctorDGV.CellContentDoubleClick += DoctorDGV_CellContentDoubleClick;
            // 
            // Doctor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1486, 600);
            Controls.Add(SearchTb);
            Controls.Add(panel1);
            Controls.Add(label9);
            Controls.Add(panel2);
            Controls.Add(label16);
            Controls.Add(DoctorDGV);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Doctor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doctor";
            Load += Doctor_Load;
            ((System.ComponentModel.ISupportInitialize)UserPb).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SearchTb;
        private PictureBox UserPb;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label UserLb;
        private Label label5;
        private Label label4;
        private Label label6;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox5;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Label label9;
        private ComboBox GenCb;
        private TextBox AddressTb;
        private Button UpdateBt;
        private Button DeleteBt;
        private Panel panel2;
        private TextBox DocPhoneTb;
        private TextBox DocNameTb;
        private Button SaveBt;
        private Label label15;
        private DateTimePicker DOBDate;
        private Label label11;
        private Label label13;
        private Label label14;
        private Label label12;
        private Label label10;
        private Label label16;
        private Guna.UI2.WinForms.Guna2DataGridView DoctorDGV;
        private ComboBox ClassCb;
    }
}