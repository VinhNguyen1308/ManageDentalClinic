using Microsoft.Data.SqlClient;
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
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace DentalClinic
{
    public partial class User : Form
    {
        MY_DB mydb = new MY_DB();
        public User()
        {
            InitializeComponent();
        }

        void populate()
        {
            MyPatient Pat = new MyPatient();
            string query = "select * from UserTbl";
            //string query = @"
            //SELECT u.UId, u.Uname, u.Upass, u.Phone, u.DocId,
            //       d.DocName, d.DocPhone, d.DocAddress, d.DocDOB, d.DocGender, d.DocClass
            //FROM UserTbl u
            //JOIN DoctorTbl d ON u.DocId = d.DocId";
            DataSet ds = Pat.ShowPatient(query);
            DataTable dt = ds.Tables[0];
            // Set the DataSource of the DataGridView to the modified DataTable
            UserDGV.DataSource = dt;

            // Hide the UID column
            UserDGV.Columns["UId"].Visible = false;
            //UserDGV.Columns["DocId"].Visible = false;

            // Set custom column headers
            UserDGV.Columns["Uname"].HeaderText = "Username";
            UserDGV.Columns["Upass"].HeaderText = "Password";
            UserDGV.Columns["Phone"].HeaderText = "Phone number";
            
            //UserDGV.Columns["DocName"].HeaderText = "Doctor Name";
            //UserDGV.Columns["DocPhone"].HeaderText = "Doctor Phone";
            //UserDGV.Columns["DocAddress"].HeaderText = "Doctor Address";
            //UserDGV.Columns["DocDOB"].HeaderText = "Doctor DOB";
            //UserDGV.Columns["DocGender"].HeaderText = "Doctor Gender";
            //UserDGV.Columns["DocClass"].HeaderText = "Doctor Class";

        }
        private bool IsUsernameTaken(string username)
        {
            bool isTaken = false;
            string checkQuery = "SELECT COUNT(*) FROM UserTbl WHERE Uname = @Username";

            using (SqlConnection conn = mydb.GetCon())
            {
                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        isTaken = true;
                    }
                }
            }
            return isTaken;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO UserTbl values ('" + UnameTb.Text + "','" + PasswordTb.Text + "','" + PhoneTb.Text + "' )";
            string username = UnameTb.Text;
            Users Pat = new Users();
            try
            {
                if (IsUsernameTaken(username))
                {
                    MessageBox.Show("Username is already taken. Please choose a different username.");
                }
                else
                {
                    // If username is not taken, proceed with insertion
                    Pat.AddUser(query);
                    MessageBox.Show("User Successfully added");
                    populate();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void User_Load(object sender, EventArgs e)
        {
            populate();
        }

        int key = 0;
        private void UserDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            UnameTb.Text = UserDGV.SelectedRows[0].Cells[1].Value.ToString();
            PasswordTb.Text = UserDGV.SelectedRows[0].Cells[2].Value.ToString();
            PhoneTb.Text = UserDGV.SelectedRows[0].Cells[3].Value.ToString();

            if (UnameTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(UserDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void DeleteBt_Click(object sender, EventArgs e)
        {
            Users Pat = new Users();
            if (key == 0)
            {
                MessageBox.Show("Select the User to Delete");
            }
            else
            {
                try
                {

                    string query = "delete from UserTbl where UId=" + key + "";
                    Pat.DeleteUser(query);
                    MessageBox.Show("User successfull Deleted");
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
            Users Pat = new Users();
            if (key == 0)
            {
                MessageBox.Show("Select The User");
            }
            else
            {
                try
                {

                    string query = "update UserTbl set Uname='" + UnameTb.Text + "', Upass='" + PasswordTb.Text + "', Phone='" + PhoneTb.Text + "' where Uid=" + key + ";";
                    Pat.DeleteUser(query);
                    MessageBox.Show("User Successfully Updated");
                    populate();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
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
    }
}
