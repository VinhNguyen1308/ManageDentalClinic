using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DentalClinic
{
    public partial class Prescription : Form
    {
        MyPrescription Pat = new MyPrescription();
        MY_DB mydb = new MY_DB();
        int key = 0;
        public Prescription()
        {
            InitializeComponent();
        }

        void filter()
        {
            string query = "select * From PrescriptionTbl Where PatName like '%" + SearchTb.Text + "%'";
            DataSet ds = Pat.ShowPrescription(query);
            PrescriptionDGV.DataSource = ds.Tables[0];
        }

        private void fillPatient()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("SELECT DISTINCT Patient FROM AppointmentTbl WHERE Status = 1", Con);
            SqlDataReader rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Patient", typeof(string));
            dt.Load(rdr);
            PatientCb.ValueMember = "Patient";
            PatientCb.DataSource = dt;
            Con.Close();
        }
        private void GetTreatment()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("select * from AppointmentTbl where Patient ='" + PatientCb.SelectedValue.ToString() + "'", Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                TreatmentTb.Text = dr["Treatment"].ToString();
            }
            Con.Close();
        }
        private void GetPrice()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("select * from TreatmentTbl where TreatName ='" + TreatmentTb.Text + "'", Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                TreatCostTb.Text = dr["TreatCost"].ToString();
            }
            Con.Close();
        }

        private void Presciption_Load(object sender, EventArgs e)
        {
            if (MyGlobal.GlobalUserRole == 1)
            {
                UserPb.Visible = false;
                UserLb.Visible = false;
                DoctorPb.Visible = false;
                DoctorLb.Visible = false;
            }
            fillPatient();
            load();
        }
        void load()
        {
            string query = "SELECT * FROM PrescriptionTbl ";
            DataSet ds = Pat.ShowPrescription(query);
            DataTable dt = ds.Tables[0];
            // Set the DataSource of the DataGridView to the modified DataTable
            PrescriptionDGV.DataSource = dt;

            PrescriptionDGV.Columns["PrescID"].Visible = false;
            // Set custom column headers
            PrescriptionDGV.Columns["PatName"].HeaderText = "Patient Name";
            PrescriptionDGV.Columns["TreatName"].HeaderText = "Treatment";
            PrescriptionDGV.Columns["TreatCost"].HeaderText = "Treatment Cost";
            PrescriptionDGV.Columns["Medicines"].HeaderText = "Medicines";
            PrescriptionDGV.Columns["MedQty"].HeaderText = "Quantity";
        }

        private void PatientCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetTreatment();
        }

        private void TreatmentTb_TextChanged(object sender, EventArgs e)
        {
            GetPrice();
        }

        private void SaveBt_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO PrescriptionTbl values ('" + PatientCb.Text + "','" + TreatmentTb.Text + "','" + TreatCostTb.Text + "','" + MedicinesTb.Text + "','" + QuantityTb.Text + "')";

            try
            {
                if (!Pat.IsValidPhoneNumber(QuantityTb.Text))
                {
                    MessageBox.Show("Invalid Quantity. Please enter only numeric characters.");
                    return;
                }
                Pat.AddPrescription(query);
                MessageBox.Show("Prescription successfull Added");
                load();
                //After Prescription, Confirm the Appointment                
                Pat.DeletePrescription("UPDATE AppointmentTbl SET Status = 0 WHERE Patient ='" + PatientCb.SelectedValue.ToString() + "'");

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }


        private void DeleteBt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select Patient");
            }
            else
            {
                try
                {

                    string query = "delete from PrescriptionTbl where PrescID=" + key + "";
                    Pat.DeletePrescription(query);
                    MessageBox.Show("Prescription successfull Deleted");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Prescription", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PrescriptionDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PatientCb.Text = PrescriptionDGV.SelectedRows[0].Cells[1].Value.ToString();
            TreatmentTb.Text = PrescriptionDGV.SelectedRows[0].Cells[2].Value.ToString();
            TreatCostTb.Text = PrescriptionDGV.SelectedRows[0].Cells[3].Value.ToString();
            MedicinesTb.Text = PrescriptionDGV.SelectedRows[0].Cells[4].Value.ToString();
            QuantityTb.Text = PrescriptionDGV.SelectedRows[0].Cells[5].Value.ToString();
            if (PatientCb.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(PrescriptionDGV.SelectedRows[0].Cells[0].Value.ToString());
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

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void PrintBt_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap imagebmp = new Bitmap(PrescriptionDGV.Width, PrescriptionDGV.Height);
            PrescriptionDGV.DrawToBitmap(imagebmp, new Rectangle(0,0, PrescriptionDGV.Width,PrescriptionDGV.Height));
            e.Graphics.DrawImage(imagebmp, 120, 120);
        }
        Bitmap bitmap;
    }
}
