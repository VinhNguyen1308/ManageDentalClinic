namespace DentalClinic
{
    partial class Dashboard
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            label9 = new Label();
            PendingAppProgress = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            PendLb = new Label();
            label2 = new Label();
            lable5 = new Label();
            Doctors = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            DoctorLb = new Label();
            PatientLb = new Label();
            UsersProgress = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            UsersLb = new Label();
            label3 = new Label();
            NextApp = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            AppLb = new Label();
            label4 = new Label();
            Patients = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            PendingAppProgress.SuspendLayout();
            Doctors.SuspendLayout();
            UsersProgress.SuspendLayout();
            NextApp.SuspendLayout();
            Patients.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._1466976;
            pictureBox1.Location = new Point(62, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(294, 110);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 157);
            panel1.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources._1466976;
            pictureBox2.Location = new Point(242, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(294, 110);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Red;
            label5.Location = new Point(760, 12);
            label5.Name = "label5";
            label5.Size = new Size(28, 27);
            label5.TabIndex = 3;
            label5.Text = "X";
            label5.Click += label5_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bookman Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(128, 64, 0);
            label9.Location = new Point(300, 169);
            label9.Name = "label9";
            label9.Size = new Size(182, 36);
            label9.TabIndex = 11;
            label9.Text = "DashBoard";
            // 
            // PendingAppProgress
            // 
            PendingAppProgress.Controls.Add(PendLb);
            PendingAppProgress.Controls.Add(label2);
            PendingAppProgress.FillColor = Color.FromArgb(200, 213, 218, 223);
            PendingAppProgress.Font = new Font("Segoe UI", 12F);
            PendingAppProgress.ForeColor = Color.White;
            PendingAppProgress.Location = new Point(98, 198);
            PendingAppProgress.Minimum = 0;
            PendingAppProgress.Name = "PendingAppProgress";
            PendingAppProgress.ProgressColor = Color.FromArgb(128, 128, 255);
            PendingAppProgress.ProgressThickness = 18;
            PendingAppProgress.ShadowDecoration.CustomizableEdges = customizableEdges6;
            PendingAppProgress.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            PendingAppProgress.Size = new Size(184, 184);
            PendingAppProgress.TabIndex = 13;
            PendingAppProgress.Text = "guna2CircleProgressBar1";
            // 
            // PendLb
            // 
            PendLb.AutoSize = true;
            PendLb.BackColor = Color.Transparent;
            PendLb.Font = new Font("Harlow Solid Italic", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            PendLb.ForeColor = Color.FromArgb(128, 64, 0);
            PendLb.Location = new Point(34, 86);
            PendLb.Name = "PendLb";
            PendLb.Size = new Size(110, 51);
            PendLb.TabIndex = 11;
            PendLb.Text = "Num";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Harrington", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 192);
            label2.Location = new Point(0, 51);
            label2.Name = "label2";
            label2.Size = new Size(183, 35);
            label2.TabIndex = 11;
            label2.Text = "Appointment";
            // 
            // lable5
            // 
            lable5.AutoSize = true;
            lable5.BackColor = Color.Transparent;
            lable5.Font = new Font("Harrington", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lable5.ForeColor = Color.FromArgb(0, 0, 192);
            lable5.Location = new Point(26, 39);
            lable5.Name = "lable5";
            lable5.Size = new Size(121, 35);
            lable5.TabIndex = 11;
            lable5.Text = "Doctors";
            // 
            // Doctors
            // 
            Doctors.Controls.Add(DoctorLb);
            Doctors.Controls.Add(lable5);
            Doctors.FillColor = Color.FromArgb(200, 213, 218, 223);
            Doctors.Font = new Font("Segoe UI", 12F);
            Doctors.ForeColor = Color.White;
            Doctors.Location = new Point(325, 293);
            Doctors.Minimum = 0;
            Doctors.Name = "Doctors";
            Doctors.ProgressColor = Color.FromArgb(255, 224, 192);
            Doctors.ProgressThickness = 18;
            Doctors.ShadowDecoration.CustomizableEdges = customizableEdges7;
            Doctors.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            Doctors.Size = new Size(172, 172);
            Doctors.TabIndex = 13;
            Doctors.Text = "guna2CircleProgressBar1";
            // 
            // DoctorLb
            // 
            DoctorLb.AutoSize = true;
            DoctorLb.BackColor = Color.Transparent;
            DoctorLb.Font = new Font("Harlow Solid Italic", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            DoctorLb.ForeColor = Color.FromArgb(128, 64, 0);
            DoctorLb.Location = new Point(26, 74);
            DoctorLb.Name = "DoctorLb";
            DoctorLb.Size = new Size(110, 51);
            DoctorLb.TabIndex = 11;
            DoctorLb.Text = "Num";
            // 
            // PatientLb
            // 
            PatientLb.AutoSize = true;
            PatientLb.BackColor = Color.Transparent;
            PatientLb.Font = new Font("Harlow Solid Italic", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            PatientLb.ForeColor = Color.FromArgb(128, 64, 0);
            PatientLb.Location = new Point(26, 74);
            PatientLb.Name = "PatientLb";
            PatientLb.Size = new Size(110, 51);
            PatientLb.TabIndex = 11;
            PatientLb.Text = "Num";
            // 
            // UsersProgress
            // 
            UsersProgress.BackColor = SystemColors.Window;
            UsersProgress.Controls.Add(UsersLb);
            UsersProgress.Controls.Add(label3);
            UsersProgress.FillColor = Color.FromArgb(200, 213, 218, 223);
            UsersProgress.Font = new Font("Segoe UI", 12F);
            UsersProgress.ForeColor = Color.White;
            UsersProgress.Location = new Point(100, 402);
            UsersProgress.Minimum = 0;
            UsersProgress.Name = "UsersProgress";
            UsersProgress.ProgressColor = Color.Yellow;
            UsersProgress.ProgressColor2 = Color.Fuchsia;
            UsersProgress.ProgressThickness = 18;
            UsersProgress.ShadowDecoration.CustomizableEdges = customizableEdges8;
            UsersProgress.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            UsersProgress.Size = new Size(182, 182);
            UsersProgress.TabIndex = 13;
            // 
            // UsersLb
            // 
            UsersLb.AutoSize = true;
            UsersLb.BackColor = Color.Transparent;
            UsersLb.Font = new Font("Harlow Solid Italic", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            UsersLb.ForeColor = Color.FromArgb(128, 64, 0);
            UsersLb.Location = new Point(32, 91);
            UsersLb.Name = "UsersLb";
            UsersLb.Size = new Size(110, 51);
            UsersLb.TabIndex = 11;
            UsersLb.Text = "Num";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Harrington", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 192);
            label3.Location = new Point(50, 43);
            label3.Name = "label3";
            label3.Size = new Size(92, 35);
            label3.TabIndex = 11;
            label3.Text = "Users";
            // 
            // NextApp
            // 
            NextApp.Controls.Add(AppLb);
            NextApp.Controls.Add(label4);
            NextApp.FillColor = Color.FromArgb(200, 213, 218, 223);
            NextApp.Font = new Font("Segoe UI", 12F);
            NextApp.ForeColor = Color.White;
            NextApp.Location = new Point(529, 402);
            NextApp.Minimum = 0;
            NextApp.Name = "NextApp";
            NextApp.ProgressColor = Color.Cyan;
            NextApp.ProgressThickness = 18;
            NextApp.ShadowDecoration.CustomizableEdges = customizableEdges9;
            NextApp.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            NextApp.Size = new Size(176, 176);
            NextApp.TabIndex = 13;
            NextApp.Text = "guna2CircleProgressBar1";
            // 
            // AppLb
            // 
            AppLb.AutoSize = true;
            AppLb.BackColor = Color.Transparent;
            AppLb.Font = new Font("Harlow Solid Italic", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            AppLb.ForeColor = Color.FromArgb(128, 64, 0);
            AppLb.Location = new Point(26, 76);
            AppLb.Name = "AppLb";
            AppLb.Size = new Size(110, 51);
            AppLb.TabIndex = 11;
            AppLb.Text = "Num";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Harrington", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 192);
            label4.Location = new Point(56, 43);
            label4.Name = "label4";
            label4.Size = new Size(80, 35);
            label4.TabIndex = 11;
            label4.Text = "Next ";
            // 
            // Patients
            // 
            Patients.Controls.Add(PatientLb);
            Patients.Controls.Add(label6);
            Patients.FillColor = Color.FromArgb(200, 213, 218, 223);
            Patients.Font = new Font("Segoe UI", 12F);
            Patients.ForeColor = Color.White;
            Patients.Location = new Point(529, 198);
            Patients.Minimum = 0;
            Patients.Name = "Patients";
            Patients.ProgressColor = Color.FromArgb(255, 128, 128);
            Patients.ProgressThickness = 18;
            Patients.ShadowDecoration.CustomizableEdges = customizableEdges10;
            Patients.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            Patients.Size = new Size(172, 172);
            Patients.TabIndex = 13;
            Patients.Text = "guna2CircleProgressBar1";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Harrington", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 192);
            label6.Location = new Point(26, 39);
            label6.Name = "label6";
            label6.Size = new Size(123, 35);
            label6.TabIndex = 11;
            label6.Text = "Patients";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 591);
            Controls.Add(Patients);
            Controls.Add(Doctors);
            Controls.Add(NextApp);
            Controls.Add(UsersProgress);
            Controls.Add(PendingAppProgress);
            Controls.Add(label9);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            PendingAppProgress.ResumeLayout(false);
            PendingAppProgress.PerformLayout();
            Doctors.ResumeLayout(false);
            Doctors.PerformLayout();
            UsersProgress.ResumeLayout(false);
            UsersProgress.PerformLayout();
            NextApp.ResumeLayout(false);
            NextApp.PerformLayout();
            Patients.ResumeLayout(false);
            Patients.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label5;
        private Label label9;
        private Guna.UI2.WinForms.Guna2CircleProgressBar PendingAppProgress;
        private Guna.UI2.WinForms.Guna2CircleProgressBar Doctors;
        private Guna.UI2.WinForms.Guna2CircleProgressBar UsersProgress;
        private Guna.UI2.WinForms.Guna2CircleProgressBar NextApp;
        private Label lable5;
        private Label PatientLb;
        private Label UsersLb;
        private Label AppLb;
        private Label PendLb;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label DoctorLb;
        private Guna.UI2.WinForms.Guna2CircleProgressBar Patients;
        private Label label6;
    }
}