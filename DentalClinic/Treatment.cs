using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DentalClinic
{
    public partial class Treatment : Form
    {
        int key = 0;
        MyTreatment Pat = new MyTreatment();
        public Treatment()
        {
            InitializeComponent();
        }
        void load()
        {
            string query = "SELECT * FROM TreatmentTbl ";
            DataSet ds = Pat.ShowTreatment(query);
            TreatmentDGV.DataSource = ds.Tables[0];
            DataTable dt = ds.Tables[0];
            // Set the DataSource of the DataGridView to the modified DataTable
            TreatmentDGV.DataSource = dt;
            
            TreatmentDGV.Columns["TreatID"].Visible = false;
            // Set custom column headers
            TreatmentDGV.Columns["TreatName"].HeaderText = "Treatment";
            TreatmentDGV.Columns["TreatCost"].HeaderText = "Treatment Cost";
            TreatmentDGV.Columns["TreatDesc"].HeaderText = "Description"; 
        }
        private void SaveBt_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO TreatmentTbl values ('" + TreatNameTb.Text + "','" + TreatCostTb.Text + "','" + TreatDescTb.Text + "')";


            try
            {
                if (!Pat.IsValidName(TreatNameTb.Text))
                {
                    MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                    return;
                }
                if (!Pat.IsValidPhoneNumber(TreatCostTb.Text))
                {
                    MessageBox.Show("Invalid Cost. Please enter only numeric characters.");
                    return;
                }
                Pat.AddTreatment(query);
                MessageBox.Show("Treatment successfull Added");
                load();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }


        void filter()
        {
            string query = "select * From TreatmentTbl Where TreatName like '%" + SearchTb.Text + "%'";
            MyPatient Pat = new MyPatient();

            DataSet ds = Pat.ShowPatient(query);
            TreatmentDGV.DataSource = ds.Tables[0];
        }
        private void TreatmentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            TreatNameTb.Text = TreatmentDGV.SelectedRows[0].Cells[1].Value.ToString();
            TreatCostTb.Text = TreatmentDGV.SelectedRows[0].Cells[2].Value.ToString();
            TreatDescTb.Text = TreatmentDGV.SelectedRows[0].Cells[3].Value.ToString();

            if (TreatNameTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(TreatmentDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }
        private void Treatment_Load(object sender, EventArgs e)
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

        private void UpdateBt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select Treatment");
            }
            else
            {
                try
                {

                    string query = "update TreatmentTbl set TreatName='" + TreatNameTb.Text + "', TreatCost='" + TreatCostTb.Text + "', TreatDesc='" + TreatDescTb.Text + "' where TreatId=" + key + "";
                    if (!Pat.IsValidName(TreatNameTb.Text))
                    {
                        MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                        return;
                    }
                    if (!Pat.IsValidPhoneNumber(TreatCostTb.Text))
                    {
                        MessageBox.Show("Invalid Cost. Please enter only numeric characters.");
                        return;
                    }
                    Pat.UpdateTreatment(query);
                    MessageBox.Show("Treatment successfull Updated");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Treatment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteBt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select Treatment");
            }
            else
            {
                try
                {

                    string query = "delete from TreatmentTbl where TreatID=" + key + "";
                    Pat.DeleteTreatment(query);
                    MessageBox.Show("Treatment successfull Deleted");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Treatment", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
