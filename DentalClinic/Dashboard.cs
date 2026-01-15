using Microsoft.Data.SqlClient;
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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            PendingAppProgress.Value = 100;
            Doctors.Value = 100;
            UsersProgress.Value = 100;
            NextApp.Value = 100;
            Patients.Value = 100;
            MY_DB mydb = new MY_DB();
            SqlConnection Con = mydb.GetCon();
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from AppointmentTbl", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            PendLb.Text = dt.Rows[0][0].ToString();

            SqlDataAdapter sda1 = new SqlDataAdapter("select count(*) from PatientTbl", Con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            PatientLb.Text = dt1.Rows[0][0].ToString();

            SqlDataAdapter sda2 = new SqlDataAdapter("select count(*) from UserTbl", Con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            UsersLb.Text = dt2.Rows[0][0].ToString();

            SqlDataAdapter sda4 = new SqlDataAdapter("select count(*) from DoctorTbl", Con);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            DoctorLb.Text = dt4.Rows[0][0].ToString();

            
            SqlDataAdapter sda3 = new SqlDataAdapter("select min(ApDate) from AppointmentTbl", Con);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            AppLb.Text = dt3.Rows[0][0].ToString();
            Con.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
