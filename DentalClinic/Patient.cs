using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Newtonsoft.Json.Linq;

namespace DentalClinic
{
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
        }

        private void SaveBt_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO PatientTbl values ('" + PatNameTb.Text + "','" + PatPhoneTb.Text + "','" + AddressTb.Text + "','" + DOBDate.Value.Date + "','" + GenCb.SelectedItem.ToString() + "','" + AllergyTb.Text + "')";
            MyPatient Pat = new MyPatient();
            try
            {
                if (!Pat.IsValidName(PatNameTb.Text))
                {
                    MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                    return;
                }
                if (!Pat.IsValidPhoneNumber(PatPhoneTb.Text))
                {
                    MessageBox.Show("Invalid PhoneNumber. Please enter only numeric characters.");
                    return;
                }
                Pat.AddPatient(query);
                MessageBox.Show("Patient successfull Added");
                load();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            if (MyGlobal.GlobalUserRole == 1)
            {
                UserPb.Visible = false;
                UserLb.Visible = false;
                DoctorPb.Visible = false;
                DoctorLb.Visible = false;
            }
            load();
        }
        void load()
        {
            MyPatient Pat = new MyPatient();
            string query = "SELECT * FROM PatientTbl ";
            DataSet ds = Pat.ShowPatient(query);
            DataTable dt = ds.Tables[0];
            // Set the DataSource of the DataGridView to the modified DataTable
            PatientDGV.DataSource = dt;

            PatientDGV.Columns["PatID"].Visible = false;
            // Set custom column headers
            PatientDGV.Columns["PatName"].HeaderText = "Patient Name";
            PatientDGV.Columns["PatPhone"].HeaderText = "Phone Number";
            PatientDGV.Columns["PatAddress"].HeaderText = "Address";
            PatientDGV.Columns["PatDOB"].HeaderText = "Day of Birth";
            PatientDGV.Columns["PatGender"].HeaderText = "Gender";
            PatientDGV.Columns["PatAllergies"].HeaderText = "Allergies";
        }

        void filter()
        {
            string query = "select * From PatientTbl Where PatName like '%" + SearchTb.Text + "%'";
            MyPatient Pat = new MyPatient();

            DataSet ds = Pat.ShowPatient(query);
            PatientDGV.DataSource = ds.Tables[0];
        }


        int key = 0;
        private void PatientDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PatNameTb.Text = PatientDGV.SelectedRows[0].Cells[1].Value.ToString();
            PatPhoneTb.Text = PatientDGV.SelectedRows[0].Cells[2].Value.ToString();
            AddressTb.Text = PatientDGV.SelectedRows[0].Cells[3].Value.ToString();
            DOBDate.Value = ((DateTime)PatientDGV.SelectedRows[0].Cells[4].Value).Date;
            GenCb.SelectedItem = PatientDGV.SelectedRows[0].Cells[5].Value.ToString();
            AllergyTb.Text = PatientDGV.SelectedRows[0].Cells[6].Value.ToString();
            if (PatNameTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(PatientDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }
        private void DeleteBt_Click(object sender, EventArgs e)
        {
            MyPatient Pat = new MyPatient();
            if (key == 0)
            {
                MessageBox.Show("Select Patient");
            }
            else
            {
                try
                {

                    string query = "delete from PatientTbl where PatID=" + key + "";
                    Pat.DeletePatient(query);
                    MessageBox.Show("Patient successfull Deleted");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void UpdateBt_Click(object sender, EventArgs e)
        {
            MyPatient Pat = new MyPatient();
            if (key == 0)
            {
                MessageBox.Show("Select Patient");
            }
            else
            {
                try
                {

                    string query = "update PatientTbl set PatName='" + PatNameTb.Text + "', PatPhone='" + PatPhoneTb.Text + "', PatAddress='" + AddressTb.Text + "', PatDOB='" + DOBDate.Value.Date + "',PatGender='" + GenCb.SelectedItem.ToString() + "', PatAllergies='" + AllergyTb.Text + "' where PatId=" + key + "";
                    if (!Pat.IsValidName(PatNameTb.Text))
                    {
                        MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                        return;
                    }
                    if (!Pat.IsValidPhoneNumber(PatPhoneTb.Text))
                    {
                        MessageBox.Show("Invalid PhoneNumber. Please enter only numeric characters.");
                        return;
                    }
                    Pat.UpdatePatient(query);
                    MessageBox.Show("Patient successfull Updated");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SearchTb_TextChanged(object sender, EventArgs e)
        {
            filter();
        }
        private void P_Click(object sender, EventArgs e)
        {
            Patient pat = new Patient();
            pat.Show();
            this.Hide();
        }

        private void T_Click(object sender, EventArgs e)
        {
            Treatment treat = new Treatment();
            treat.Show();
            this.Hide();
        }

        private void A_Click(object sender, EventArgs e)
        {
            Appointment app = new Appointment();
            app.Show();
            this.Hide();
        }
        private void Pr_Click(object sender, EventArgs e)
        {
            Prescription pres = new Prescription();
            pres.Show();
            this.Hide();
        }
        private void Db_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
        }

        private void Out_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void U_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.Show();
            this.Hide();
        }
        private void D_Click(object sender, EventArgs e)
        {
            Doctor doc = new Doctor();
            doc.Show();
            this.Hide();
        }
    }
}
