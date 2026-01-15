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
using Microsoft.Data.SqlClient;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace DentalClinic
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();

        }

        MY_DB mydb = new MY_DB();

        private void fillPatient()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("select PatName from PatientTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PatName", typeof(string));
            dt.Load(rdr);
            PatientCb.ValueMember = "PatName";
            PatientCb.DataSource = dt;
            Con.Close();

        }

        private void fillDoctor()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("select DocName from DoctorTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("DocName", typeof(string));
            dt.Load(rdr);
            DoctorCb.ValueMember = "DocName";
            DoctorCb.DataSource = dt;
            Con.Close();

        }

        private void fillTreatment()
        {
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlCommand cmd = new SqlCommand("select TreatName from TreatmentTbl", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("TreatName", typeof(string));
            dt.Load(rdr);
            TreatmentCb.ValueMember = "TreatName";
            TreatmentCb.DataSource = dt;
            Con.Close();

        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            if (MyGlobal.GlobalUserRole == 1)
            {
                UserPb.Visible = false;
                UsersLb.Visible = false;
                DoctorPb.Visible = false;
                DoctorLb.Visible = false;
            }
            fillPatient();
            fillDoctor();
            fillTreatment();
            populate();
        }

        void populate()
        {
            MyPrescription Pat = new MyPrescription();
            string query = "select * from AppointmentTbl";
            DataSet ds = Pat.ShowPrescription(query);
            DataTable dt = ds.Tables[0];
            // Add a new column to the DataTable for the string status
            dt.Columns.Add("StatusString", typeof(string));

            // Populate the new column based on the numeric Status column
            foreach (DataRow row in dt.Rows)
            {
                int status = -1;
                if (row["Status"] != null)
                {
                    status = Convert.ToInt32(row["Status"]);
                }
                switch (status)
                {
                    case 0:
                        row["StatusString"] = "Done";
                        break;
                    case 1:
                        row["StatusString"] = "Pending";
                        break;
                    case 2:
                        row["StatusString"] = "Cancel";
                        break;
                    default:
                        row["StatusString"] = "Unknown"; // Handle unexpected values
                        break;
                }
            }
            // Set the DataSource of the DataGridView to the modified DataTable
            AppointmentDGV.DataSource = dt;

            // Optionally, hide the original numeric Status column
            AppointmentDGV.Columns["Status"].Visible = false;
            AppointmentDGV.Columns["ApID"].Visible = false;
            // Set custom column headers
            AppointmentDGV.Columns["Patient"].HeaderText = "Patient Name";
            AppointmentDGV.Columns["Doctor"].HeaderText = "Doctor Name";
            AppointmentDGV.Columns["Treatment"].HeaderText = "Treatment";
            AppointmentDGV.Columns["ApDate"].HeaderText = "Date of Appointment";
            AppointmentDGV.Columns["ApTime"].HeaderText = "Time of Appointment";
            AppointmentDGV.Columns["StatusString"].HeaderText = "Status";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO AppointmentTbl values ('" + PatientCb.SelectedValue.ToString() + "','" + DoctorCb.SelectedValue.ToString() + "' ,'" + TreatmentCb.SelectedValue.ToString() + "','" + Date.Value.Date + "', '" + Time.Value.TimeOfDay + "','1'  )";

            Appointments Pat = new Appointments();
            try
            {
                Pat.AddTreatment(query);
                MessageBox.Show("Appointment Successfully Recorded");
                populate();
                string queryFindDocId = "SELECT DocId FROM DoctorTbl WHERE DocName = '" + DoctorCb.SelectedValue.ToString() + "'";
                int doctorId;

                using (SqlConnection connection = mydb.GetCon())
                {
                    SqlCommand command = new SqlCommand(queryFindDocId, connection);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            doctorId = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show("Doctor not found with the provided name.");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error finding Doctor Id: " + ex.Message);
                        return;
                    }
                }
                string queryUpdatePatients = @"
                WITH PatientList AS (
                    SELECT 
                        a.Doctor,
                        STRING_AGG(a.Patient, ', ') AS Patients
                    FROM 
                        AppointmentTbl a
                    GROUP BY 
                        a.Doctor
                )
                UPDATE d
                SET d.Patients = p.Patients
                FROM DoctorTbl d
                JOIN PatientList p ON d.DocName = p.Doctor
                WHERE d.DocId = '" + doctorId + "'";

                Pat.UpdateTreatment(queryUpdatePatients);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        int key = 0;
        private void AppointmentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PatientCb.Text = AppointmentDGV.SelectedRows[0].Cells[1].Value.ToString();
            DoctorCb.Text = AppointmentDGV.SelectedRows[0].Cells[2].Value.ToString();

            TreatmentCb.Text = AppointmentDGV.SelectedRows[0].Cells[3].Value.ToString();
            Date.Value = ((DateTime)AppointmentDGV.SelectedRows[0].Cells[4].Value).Date;
            if (AppointmentDGV.SelectedRows[0].Cells[5].Value != null)
            {
                TimeSpan timeSpanValue = (TimeSpan)AppointmentDGV.SelectedRows[0].Cells[5].Value;
                Time.Value = DateTime.Today.Add(timeSpanValue);
            }

            if (PatientCb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(AppointmentDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void DeleteBt_Click(object sender, EventArgs e)
        {
            MyPatient Pat = new MyPatient();
            if (key == 0)
            {
                MessageBox.Show("Select the appointment to Cancel");
            }
            else
            {
                try
                {

                    string query = "UPDATE AppointmentTbl SET Status = 2 WHERE ApID = " + key + "";
                    Pat.DeletePatient(query);
                    MessageBox.Show("Treatment successfully Cancel");
                    populate(); ;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Treatment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateBt_Click(object sender, EventArgs e)
        {
            MyPatient Pat = new MyPatient();
            if (key == 0)
            {
                MessageBox.Show("Select The Appointment");
            }
            else
            {
                try
                {

                    string query = "update AppointmentTbl set Patient='" + PatientCb.SelectedValue.ToString() + "',Doctor='" + DoctorCb.SelectedValue.ToString() + "' , Treatment='" + TreatmentCb.SelectedValue.ToString() + "', ApDate='" + Date.Value.Date + "',ApTime='" + Time.Value.TimeOfDay + "' where ApId=" + key + ";";
                    Pat.DeletePatient(query);
                    MessageBox.Show("Appointment Successfully Updated");
                    populate();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void SearchTb_TextChanged(object sender, EventArgs e)
        {
            string filterText = SearchTb.Text.Trim().ToLower();

            foreach (DataGridViewRow row in AppointmentDGV.Rows)
            {
                if (row.Cells["Patient"].Value != null)
                {
                    string patientName = row.Cells["Patient"].Value.ToString().ToLower();
                    if (patientName.Contains(filterText))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }
            }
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
        private void PendingRb_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in AppointmentDGV.Rows)
            {
                if (row.Cells["Status"].Value != null)
                {
                    int status = Convert.ToInt32(row.Cells["Status"].Value);
                    // Assuming '1' is the value for 'Pending' status
                    if (status != 1)
                    {
                        row.Visible = false;
                    }
                    else
                    {
                        row.Visible = true;
                    }
                }
            }
        }

        private void ClearBt_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM AppointmentTbl WHERE Status = 0 OR Status = 2";

            using (SqlConnection connection = mydb.GetCon())
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    MessageBox.Show($"{rowsAffected} appointment(s) deleted.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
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

                    string query = "delete from AppointmentTbl where ApID=" + key + "";
                    Pat.DeletePatient(query);
                    MessageBox.Show("Patient successfull Deleted");
                    populate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
