namespace DentalClinic
{
    partial class Appointment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Appointment));
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            panel1 = new Panel();
            DoctorLb = new Label();
            DoctorPb = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox8 = new PictureBox();
            UserPb = new PictureBox();
            label8 = new Label();
            label7 = new Label();
            UsersLb = new Label();
            label5 = new Label();
            T = new Label();
            P = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            label9 = new Label();
            panel2 = new Panel();
            UpdateBt = new Button();
            DeleteBt = new Button();
            button1 = new Button();
            Time = new DateTimePicker();
            Date = new DateTimePicker();
            DoctorCb = new ComboBox();
            PatientCb = new ComboBox();
            TreatmentCb = new ComboBox();
            label13 = new Label();
            label3 = new Label();
            label12 = new Label();
            label10 = new Label();
            label11 = new Label();
            AppointmentDGV = new Guna.UI2.WinForms.Guna2DataGridView();
            label16 = new Label();
            SearchTb = new TextBox();
            PendingCb = new Guna.UI2.WinForms.Guna2CheckBox();
            ClearBt = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorPb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UserPb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AppointmentDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(DoctorLb);
            panel1.Controls.Add(DoctorPb);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox8);
            panel1.Controls.Add(UserPb);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(UsersLb);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(T);
            panel1.Controls.Add(P);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 627);
            panel1.TabIndex = 0;
            // 
            // DoctorLb
            // 
            DoctorLb.AutoSize = true;
            DoctorLb.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DoctorLb.Location = new Point(88, 121);
            DoctorLb.Name = "DoctorLb";
            DoctorLb.Size = new Size(69, 25);
            DoctorLb.TabIndex = 17;
            DoctorLb.Text = "Doctor";
            DoctorLb.Click += D_Click;
            // 
            // DoctorPb
            // 
            DoctorPb.Image = (Image)resources.GetObject("DoctorPb.Image");
            DoctorPb.Location = new Point(15, 100);
            DoctorPb.Name = "DoctorPb";
            DoctorPb.Size = new Size(62, 46);
            DoctorPb.SizeMode = PictureBoxSizeMode.Zoom;
            DoctorPb.TabIndex = 16;
            DoctorPb.TabStop = false;
            DoctorPb.Click += D_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(6, 533);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(62, 38);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 9;
            pictureBox6.TabStop = false;
            pictureBox6.Click += Out_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(3, 394);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(65, 39);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 9;
            pictureBox8.TabStop = false;
            pictureBox8.Click += Db_Click;
            // 
            // UserPb
            // 
            UserPb.Image = (Image)resources.GetObject("UserPb.Image");
            UserPb.Location = new Point(6, 463);
            UserPb.Name = "UserPb";
            UserPb.Size = new Size(65, 39);
            UserPb.SizeMode = PictureBoxSizeMode.Zoom;
            UserPb.TabIndex = 14;
            UserPb.TabStop = false;
            UserPb.Click += U_Click;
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
            label7.Location = new Point(85, 408);
            label7.Name = "label7";
            label7.Size = new Size(108, 25);
            label7.TabIndex = 3;
            label7.Text = "Dashboard";
            label7.Click += Db_Click;
            // 
            // UsersLb
            // 
            UsersLb.AutoSize = true;
            UsersLb.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsersLb.Location = new Point(85, 477);
            UsersLb.Name = "UsersLb";
            UsersLb.Size = new Size(63, 25);
            UsersLb.TabIndex = 3;
            UsersLb.Text = "Users";
            UsersLb.Click += U_Click;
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
            // T
            // 
            T.AutoSize = true;
            T.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            T.Location = new Point(85, 263);
            T.Name = "T";
            T.Size = new Size(101, 25);
            T.TabIndex = 3;
            T.Text = "Treatment";
            T.Click += T_Click;
            // 
            // P
            // 
            P.AutoSize = true;
            P.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            P.Location = new Point(88, 184);
            P.Name = "P";
            P.Size = new Size(72, 25);
            P.TabIndex = 3;
            P.Text = "Patient";
            P.Click += P_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bookman Old Style", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(103, 50);
            label2.Name = "label2";
            label2.Size = new Size(122, 20);
            label2.TabIndex = 2;
            label2.Text = "Appointment";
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
            pictureBox2.Location = new Point(6, 180);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 46);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            pictureBox2.Click += P_Click;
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
            pictureBox3.Location = new Point(6, 249);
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
            label9.Location = new Point(297, 12);
            label9.Name = "label9";
            label9.Size = new Size(220, 36);
            label9.TabIndex = 2;
            label9.Text = "Appointment";
            // 
            // panel2
            // 
            panel2.Controls.Add(UpdateBt);
            panel2.Controls.Add(DeleteBt);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(Time);
            panel2.Controls.Add(Date);
            panel2.Controls.Add(DoctorCb);
            panel2.Controls.Add(PatientCb);
            panel2.Controls.Add(TreatmentCb);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label11);
            panel2.Location = new Point(286, 75);
            panel2.Name = "panel2";
            panel2.Size = new Size(1155, 229);
            panel2.TabIndex = 3;
            // 
            // UpdateBt
            // 
            UpdateBt.BackColor = Color.FromArgb(0, 192, 0);
            UpdateBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            UpdateBt.ForeColor = SystemColors.ActiveCaptionText;
            UpdateBt.Location = new Point(636, 171);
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
            DeleteBt.Location = new Point(829, 171);
            DeleteBt.Name = "DeleteBt";
            DeleteBt.Size = new Size(171, 42);
            DeleteBt.TabIndex = 11;
            DeleteBt.Text = "Cancel";
            DeleteBt.UseVisualStyleBackColor = false;
            DeleteBt.Click += DeleteBt_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 192);
            button1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(447, 173);
            button1.Name = "button1";
            button1.Size = new Size(171, 39);
            button1.TabIndex = 6;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Time
            // 
            Time.Font = new Font("Century Gothic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Time.Format = DateTimePickerFormat.Time;
            Time.Location = new Point(714, 84);
            Time.Name = "Time";
            Time.ShowUpDown = true;
            Time.Size = new Size(387, 36);
            Time.TabIndex = 4;
            // 
            // Date
            // 
            Date.Font = new Font("Century Gothic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Date.Format = DateTimePickerFormat.Short;
            Date.Location = new Point(714, 23);
            Date.Name = "Date";
            Date.Size = new Size(387, 36);
            Date.TabIndex = 4;
            // 
            // DoctorCb
            // 
            DoctorCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DoctorCb.FormattingEnabled = true;
            DoctorCb.Location = new Point(146, 145);
            DoctorCb.Name = "DoctorCb";
            DoctorCb.Size = new Size(277, 35);
            DoctorCb.TabIndex = 0;
            // 
            // PatientCb
            // 
            PatientCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            PatientCb.FormattingEnabled = true;
            PatientCb.Location = new Point(146, 22);
            PatientCb.Name = "PatientCb";
            PatientCb.Size = new Size(277, 35);
            PatientCb.TabIndex = 0;
            // 
            // TreatmentCb
            // 
            TreatmentCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            TreatmentCb.FormattingEnabled = true;
            TreatmentCb.Location = new Point(146, 84);
            TreatmentCb.Name = "TreatmentCb";
            TreatmentCb.Size = new Size(277, 35);
            TreatmentCb.TabIndex = 0;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(611, 89);
            label13.Name = "label13";
            label13.Size = new Size(56, 25);
            label13.TabIndex = 3;
            label13.Text = "Time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 155);
            label3.Name = "label3";
            label3.Size = new Size(69, 25);
            label3.TabIndex = 3;
            label3.Text = "Doctor";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(611, 25);
            label12.Name = "label12";
            label12.Size = new Size(53, 25);
            label12.TabIndex = 3;
            label12.Text = "Date";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(11, 32);
            label10.Name = "label10";
            label10.Size = new Size(72, 25);
            label10.TabIndex = 3;
            label10.Text = "Patient";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(6, 90);
            label11.Name = "label11";
            label11.Size = new Size(101, 25);
            label11.TabIndex = 3;
            label11.Text = "Treatment";
            // 
            // AppointmentDGV
            // 
            dataGridViewCellStyle7.BackColor = Color.White;
            AppointmentDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            AppointmentDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            AppointmentDGV.ColumnHeadersHeight = 25;
            AppointmentDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            AppointmentDGV.DefaultCellStyle = dataGridViewCellStyle9;
            AppointmentDGV.GridColor = Color.FromArgb(231, 229, 255);
            AppointmentDGV.Location = new Point(296, 375);
            AppointmentDGV.Name = "AppointmentDGV";
            AppointmentDGV.RowHeadersVisible = false;
            AppointmentDGV.RowHeadersWidth = 51;
            AppointmentDGV.Size = new Size(1155, 196);
            AppointmentDGV.TabIndex = 19;
            AppointmentDGV.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            AppointmentDGV.ThemeStyle.AlternatingRowsStyle.Font = null;
            AppointmentDGV.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            AppointmentDGV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            AppointmentDGV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            AppointmentDGV.ThemeStyle.BackColor = Color.White;
            AppointmentDGV.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            AppointmentDGV.ThemeStyle.HeaderStyle.BackColor = Color.Blue;
            AppointmentDGV.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            AppointmentDGV.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            AppointmentDGV.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            AppointmentDGV.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            AppointmentDGV.ThemeStyle.HeaderStyle.Height = 25;
            AppointmentDGV.ThemeStyle.ReadOnly = false;
            AppointmentDGV.ThemeStyle.RowsStyle.BackColor = Color.White;
            AppointmentDGV.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            AppointmentDGV.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            AppointmentDGV.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            AppointmentDGV.ThemeStyle.RowsStyle.Height = 29;
            AppointmentDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            AppointmentDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            AppointmentDGV.CellContentClick += AppointmentDGV_CellContentClick;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(672, 315);
            label16.Name = "label16";
            label16.Size = new Size(75, 23);
            label16.TabIndex = 21;
            label16.Text = "Search:";
            // 
            // SearchTb
            // 
            SearchTb.BackColor = Color.Gainsboro;
            SearchTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SearchTb.Location = new Point(770, 310);
            SearchTb.Name = "SearchTb";
            SearchTb.Size = new Size(279, 36);
            SearchTb.TabIndex = 20;
            SearchTb.TextChanged += SearchTb_TextChanged;
            // 
            // PendingCb
            // 
            PendingCb.AutoSize = true;
            PendingCb.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            PendingCb.CheckedState.BorderRadius = 0;
            PendingCb.CheckedState.BorderThickness = 0;
            PendingCb.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            PendingCb.Location = new Point(297, 324);
            PendingCb.Name = "PendingCb";
            PendingCb.Size = new Size(118, 24);
            PendingCb.TabIndex = 23;
            PendingCb.Text = "Pending Only";
            PendingCb.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            PendingCb.UncheckedState.BorderRadius = 0;
            PendingCb.UncheckedState.BorderThickness = 0;
            PendingCb.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            PendingCb.CheckedChanged += PendingRb_CheckedChanged;
            // 
            // ClearBt
            // 
            ClearBt.BackColor = Color.FromArgb(255, 192, 192);
            ClearBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            ClearBt.ForeColor = SystemColors.ActiveCaptionText;
            ClearBt.Location = new Point(1076, 321);
            ClearBt.Name = "ClearBt";
            ClearBt.Size = new Size(172, 42);
            ClearBt.TabIndex = 11;
            ClearBt.Text = "Clear";
            ClearBt.UseVisualStyleBackColor = false;
            ClearBt.Click += ClearBt_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(1254, 321);
            button2.Name = "button2";
            button2.Size = new Size(171, 42);
            button2.TabIndex = 24;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Appointment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1463, 627);
            Controls.Add(button2);
            Controls.Add(PendingCb);
            Controls.Add(ClearBt);
            Controls.Add(label16);
            Controls.Add(SearchTb);
            Controls.Add(AppointmentDGV);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label9);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Appointment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointment";
            Load += Appointment_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorPb).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)UserPb).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AppointmentDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label8;
        private Label label7;
        private Label UsersLb;
        private Label label5;
        private Label T;
        private Label P;
        private PictureBox pictureBox4;
        private Label label9;
        private Panel panel2;
        private ComboBox TreatmentCb;
        private DateTimePicker Date;
        private Label label13;
        private Label label12;
        private Label label10;
        private Label label11;
        private DateTimePicker Time;
        private Button button1;
        private ComboBox PatientCb;
        private PictureBox UserPb;
        private PictureBox pictureBox8;
        private PictureBox pictureBox6;
        private Button UpdateBt;
        private Button DeleteBt;
        private Guna.UI2.WinForms.Guna2DataGridView AppointmentDGV;
        private Label label16;
        private TextBox SearchTb;
        private Guna.UI2.WinForms.Guna2CheckBox PendingCb;
        private Label DoctorLb;
        private PictureBox DoctorPb;
        private ComboBox DoctorCb;
        private Label label3;
        private Button ClearBt;
        private Button button2;
    }
}