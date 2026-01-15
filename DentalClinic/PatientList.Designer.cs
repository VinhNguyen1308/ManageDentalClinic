namespace DentalClinic
{
    partial class PatientList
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
            label9 = new Label();
            label10 = new Label();
            PatientTb = new TextBox();
            DocNameTb = new TextBox();
            label1 = new Label();
            SaveBt = new Button();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Bookman Old Style", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(128, 64, 0);
            label9.Location = new Point(125, 35);
            label9.Name = "label9";
            label9.Size = new Size(283, 47);
            label9.TabIndex = 19;
            label9.Text = "Patients List";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(84, 134);
            label10.Name = "label10";
            label10.Size = new Size(69, 25);
            label10.TabIndex = 20;
            label10.Text = "Doctor";
            // 
            // PatientTb
            // 
            PatientTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            PatientTb.Location = new Point(30, 235);
            PatientTb.Multiline = true;
            PatientTb.Name = "PatientTb";
            PatientTb.Size = new Size(492, 203);
            PatientTb.TabIndex = 21;
            // 
            // DocNameTb
            // 
            DocNameTb.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            DocNameTb.Location = new Point(174, 123);
            DocNameTb.Name = "DocNameTb";
            DocNameTb.Size = new Size(279, 36);
            DocNameTb.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(206, 196);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 20;
            label1.Text = "Patients:";
            // 
            // SaveBt
            // 
            SaveBt.BackColor = Color.FromArgb(128, 255, 255);
            SaveBt.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold);
            SaveBt.ForeColor = SystemColors.ActiveCaptionText;
            SaveBt.Location = new Point(174, 449);
            SaveBt.Name = "SaveBt";
            SaveBt.Size = new Size(171, 33);
            SaveBt.TabIndex = 24;
            SaveBt.Text = "Cancel";
            SaveBt.UseVisualStyleBackColor = false;
            SaveBt.Click += SaveBt_Click;
            // 
            // PatientList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(548, 494);
            Controls.Add(SaveBt);
            Controls.Add(PatientTb);
            Controls.Add(DocNameTb);
            Controls.Add(label1);
            Controls.Add(label10);
            Controls.Add(label9);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PatientList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PatientList";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label9;
        private Label label10;
        private Label label1;
        private Button SaveBt;
        public TextBox DocNameTb;
        public TextBox PatientTb;
    }
}