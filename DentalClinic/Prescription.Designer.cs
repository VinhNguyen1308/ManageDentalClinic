namespace DentalClinic
{
    partial class Prescription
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Prescription));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            DoctorLb = new Label();
            DoctorPb = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            UserPb = new PictureBox();
            label8 = new Label();
            label7 = new Label();
            UserLb = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            DeleteBt = new Button();
            SaveBt = new Button();
            PatientCb = new ComboBox();
            label13 = new Label();
            MedicinesTb = new TextBox();
            TreatmentTb = new TextBox();
            TreatCostTb = new TextBox();
            QuantityTb = new TextBox();
            label12 = new Label();
            label15 = new Label();
            label14 = new Label();
            label11 = new Label();
            label9 = new Label();
            label16 = new Label();
            PrescriptionDGV = new Guna.UI2.WinForms.Guna2DataGridView();
            SearchTb = new TextBox();
            PrintBt = new Button();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorPb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UserPb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PrescriptionDGV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(DoctorLb);
            panel1.Controls.Add(DoctorPb);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(UserPb);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(UserLb);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 624);
            panel1.TabIndex = 3;
            // 
            // DoctorLb
            // 
            DoctorLb.AutoSize = true;
            DoctorLb.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DoctorLb.Location = new Point(89, 129);
            DoctorLb.Name = "DoctorLb";
            DoctorLb.Size = new Size(69, 25);
            DoctorLb.TabIndex = 19;
            DoctorLb.Text = "Doctor";
            DoctorLb.Click += D_Click;
            // 
            // DoctorPb
            // 
            DoctorPb.Image = (Image)resources.GetObject("DoctorPb.Image");
            DoctorPb.Location = new Point(10, 108);
            DoctorPb.Name = "DoctorPb";
            DoctorPb.Size = new Size(62, 46);
            DoctorPb.SizeMode = PictureBoxSizeMode.Zoom;
            DoctorPb.TabIndex = 18;
            DoctorPb.TabStop = false;
            DoctorPb.Click += D_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(7, 552);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(62, 38);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 6;
            pictureBox7.TabStop = false;
            pictureBox7.Click += Out_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(4, 411);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(65, 39);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 5;
            pictureBox6.TabStop = false;
            pictureBox6.Click += Db_Click;
            // 
            // UserPb
            // 
            UserPb.Image = (Image)resources.GetObject("UserPb.Image");
            UserPb.Location = new Point(7, 479);
            UserPb.Name = "UserPb";
            UserPb.Size = new Size(65, 39);
            UserPb.SizeMode = PictureBoxSizeMode.Zoom;
            UserPb.TabIndex = 4;
            UserPb.TabStop = false;
            UserPb.Click += U_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(89, 565);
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
            label7.Location = new Point(89, 425);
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
            UserLb.Location = new Point(89, 493);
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
            label5.Location = new Point(89, 262);
            label5.Name = "label5";
            label5.Size = new Size(101, 25);
            label5.TabIndex = 3;
            label5.Text = "Treatment";
            label5.Click += T_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(89, 343);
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
            label3.Location = new Point(89, 199);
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
            label2.Size = new Size(115, 20);
            label2.TabIndex = 2;
            label2.Text = "Prescription";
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
            pictureBox2.Location = new Point(10, 188);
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
            pictureBox4.Location = new Point(7, 343);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(65, 39);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            pictureBox4.Click += A_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(7, 262);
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
            // panel2
            // 
            panel2.Controls.Add(DeleteBt);
            panel2.Controls.Add(SaveBt);
            panel2.Controls.Add(PatientCb);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(MedicinesTb);
            panel2.Controls.Add(TreatmentTb);
            panel2.Controls.Add(TreatCostTb);
            panel2.Controls.Add(QuantityTb);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label11);
            panel2.Location = new Point(280, 46);
            panel2.Name = "panel2";
            panel2.Size = new Size(1155, 312);
            panel2.TabIndex = 11;
            // 
            // DeleteBt
            // 
            DeleteBt.BackColor = Color.Red;
            DeleteBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DeleteBt.ForeColor = SystemColors.ActiveCaptionText;
            DeleteBt.Location = new Point(739, 228);
            DeleteBt.Name = "DeleteBt";
            DeleteBt.Size = new Size(171, 42);
            DeleteBt.TabIndex = 11;
            DeleteBt.Text = "Delete";
            DeleteBt.UseVisualStyleBackColor = false;
            DeleteBt.Click += DeleteBt_Click;
            // 
            // SaveBt
            // 
            SaveBt.BackColor = Color.FromArgb(128, 255, 255);
            SaveBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SaveBt.ForeColor = SystemColors.ActiveCaptionText;
            SaveBt.Location = new Point(542, 228);
            SaveBt.Name = "SaveBt";
            SaveBt.Size = new Size(171, 42);
            SaveBt.TabIndex = 12;
            SaveBt.Text = "Save";
            SaveBt.UseVisualStyleBackColor = false;
            SaveBt.Click += SaveBt_Click;
            // 
            // PatientCb
            // 
            PatientCb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            PatientCb.FormattingEnabled = true;
            PatientCb.Location = new Point(671, 33);
            PatientCb.Name = "PatientCb";
            PatientCb.Size = new Size(277, 35);
            PatientCb.TabIndex = 8;
            PatientCb.SelectionChangeCommitted += PatientCb_SelectionChangeCommitted;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(7, 29);
            label13.Name = "label13";
            label13.Size = new Size(101, 25);
            label13.TabIndex = 9;
            label13.Text = "Treatment";
            // 
            // MedicinesTb
            // 
            MedicinesTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            MedicinesTb.Location = new Point(145, 99);
            MedicinesTb.Multiline = true;
            MedicinesTb.Name = "MedicinesTb";
            MedicinesTb.Size = new Size(279, 123);
            MedicinesTb.TabIndex = 7;
            // 
            // TreatmentTb
            // 
            TreatmentTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            TreatmentTb.Location = new Point(143, 29);
            TreatmentTb.Name = "TreatmentTb";
            TreatmentTb.Size = new Size(279, 36);
            TreatmentTb.TabIndex = 7;
            TreatmentTb.TextChanged += TreatmentTb_TextChanged;
            // 
            // TreatCostTb
            // 
            TreatCostTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            TreatCostTb.Location = new Point(671, 104);
            TreatCostTb.Name = "TreatCostTb";
            TreatCostTb.Size = new Size(279, 36);
            TreatCostTb.TabIndex = 7;
            // 
            // QuantityTb
            // 
            QuantityTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            QuantityTb.Location = new Point(671, 174);
            QuantityTb.Name = "QuantityTb";
            QuantityTb.Size = new Size(279, 36);
            QuantityTb.TabIndex = 7;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(540, 32);
            label12.Name = "label12";
            label12.Size = new Size(72, 25);
            label12.TabIndex = 3;
            label12.Text = "Patient";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(540, 104);
            label15.Name = "label15";
            label15.Size = new Size(53, 25);
            label15.TabIndex = 3;
            label15.Text = "Cost";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(540, 174);
            label14.Name = "label14";
            label14.Size = new Size(85, 25);
            label14.TabIndex = 3;
            label14.Text = "Quantity";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(7, 99);
            label11.Name = "label11";
            label11.Size = new Size(101, 25);
            label11.TabIndex = 3;
            label11.Text = "Medicines";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bookman Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(128, 64, 0);
            label9.Location = new Point(291, 7);
            label9.Name = "label9";
            label9.Size = new Size(207, 36);
            label9.TabIndex = 10;
            label9.Text = "Prescription";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(674, 369);
            label16.Name = "label16";
            label16.Size = new Size(75, 23);
            label16.TabIndex = 14;
            label16.Text = "Search:";
            // 
            // PrescriptionDGV
            // 
            dataGridViewCellStyle4.BackColor = Color.White;
            PrescriptionDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            PrescriptionDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            PrescriptionDGV.ColumnHeadersHeight = 25;
            PrescriptionDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            PrescriptionDGV.DefaultCellStyle = dataGridViewCellStyle6;
            PrescriptionDGV.GridColor = Color.FromArgb(231, 229, 255);
            PrescriptionDGV.Location = new Point(280, 406);
            PrescriptionDGV.Name = "PrescriptionDGV";
            PrescriptionDGV.RowHeadersVisible = false;
            PrescriptionDGV.RowHeadersWidth = 51;
            PrescriptionDGV.Size = new Size(1155, 165);
            PrescriptionDGV.TabIndex = 15;
            PrescriptionDGV.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            PrescriptionDGV.ThemeStyle.AlternatingRowsStyle.Font = null;
            PrescriptionDGV.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            PrescriptionDGV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            PrescriptionDGV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            PrescriptionDGV.ThemeStyle.BackColor = Color.White;
            PrescriptionDGV.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            PrescriptionDGV.ThemeStyle.HeaderStyle.BackColor = Color.Blue;
            PrescriptionDGV.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            PrescriptionDGV.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            PrescriptionDGV.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            PrescriptionDGV.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            PrescriptionDGV.ThemeStyle.HeaderStyle.Height = 25;
            PrescriptionDGV.ThemeStyle.ReadOnly = false;
            PrescriptionDGV.ThemeStyle.RowsStyle.BackColor = Color.White;
            PrescriptionDGV.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            PrescriptionDGV.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            PrescriptionDGV.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            PrescriptionDGV.ThemeStyle.RowsStyle.Height = 29;
            PrescriptionDGV.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            PrescriptionDGV.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            PrescriptionDGV.CellContentClick += PrescriptionDGV_CellContentClick;
            // 
            // SearchTb
            // 
            SearchTb.BackColor = Color.Gainsboro;
            SearchTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SearchTb.Location = new Point(772, 364);
            SearchTb.Name = "SearchTb";
            SearchTb.Size = new Size(279, 36);
            SearchTb.TabIndex = 7;
            SearchTb.TextChanged += SearchTb_TextChanged;
            // 
            // PrintBt
            // 
            PrintBt.BackColor = Color.Fuchsia;
            PrintBt.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PrintBt.Location = new Point(719, 577);
            PrintBt.Name = "PrintBt";
            PrintBt.Size = new Size(211, 35);
            PrintBt.TabIndex = 16;
            PrintBt.Text = "Print";
            PrintBt.UseVisualStyleBackColor = false;
            PrintBt.Click += PrintBt_Click;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Prescription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1445, 624);
            Controls.Add(PrintBt);
            Controls.Add(PrescriptionDGV);
            Controls.Add(label16);
            Controls.Add(panel2);
            Controls.Add(label9);
            Controls.Add(panel1);
            Controls.Add(SearchTb);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Prescription";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Presciption";
            Load += Presciption_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DoctorPb).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)UserPb).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PrescriptionDGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label8;
        private Label label7;
        private Label UserLb;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label13;
        private TextBox MedicinesTb;
        private TextBox TreatCostTb;
        private TextBox QuantityTb;
        private Label label12;
        private Label label15;
        private Label label14;
        private Label label11;
        private Label label9;
        private PictureBox UserPb;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Label label16;
        private ComboBox PatientCb;
        private Guna.UI2.WinForms.Guna2DataGridView PrescriptionDGV;
        private TextBox TreatmentTb;
        private Button DeleteBt;
        private Button SaveBt;
        private TextBox SearchTb;
        private Button PrintBt;
        private PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private Label DoctorLb;
        private PictureBox DoctorPb;
    }
}