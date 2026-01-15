using Microsoft.VisualBasic.Devices;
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
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
        }

        private void SaveBt_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO DoctorTbl values ('" + DocNameTb.Text + "','" + DocPhoneTb.Text + "','" + AddressTb.Text + "','" + DOBDate.Value.Date + "','" + GenCb.SelectedItem.ToString() + "','" + ClassCb.SelectedItem.ToString() + "')";
            MyDoctor Pat = new MyDoctor();
            try
            {
                if (!Pat.IsValidName(DocNameTb.Text))
                {
                    MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                    return;
                }
                if (!Pat.IsValidPhoneNumber(DocPhoneTb.Text))
                {
                    MessageBox.Show("Invalid PhoneNumber. Please enter only numeric characters.");
                    return;
                }
                int born_year = DOBDate.Value.Year;
                int this_year = DateTime.Now.Year;
                //  sv tu 10-100,  co the thay doi
                if (((this_year - born_year) < 10))
                {
                    MessageBox.Show("Too young to be a Doctor, LOL!!!", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (((this_year - born_year) > 100))
                {
                    MessageBox.Show("Too old to be a Doctor, Boomer!!!", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Pat.AddDoctor(query);
                MessageBox.Show("Doctor successfull Added");
                load();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }


        void load()
        {
            MyDoctor Pat = new MyDoctor();
            string query = "SELECT * FROM DoctorTbl ";
            DataSet ds = Pat.ShowDoctor(query);
            DataTable dt = ds.Tables[0];
            // Set the DataSource of the DataGridView to the modified DataTable
            DoctorDGV.DataSource = dt;

            DoctorDGV.Columns["DocID"].Visible = false;
            // Set custom column headers
            DoctorDGV.Columns["DocName"].HeaderText = "Doctor Name";
            DoctorDGV.Columns["DocPhone"].HeaderText = "Phone Number";
            DoctorDGV.Columns["DocAddress"].HeaderText = "Address";
            DoctorDGV.Columns["DocDOB"].HeaderText = "Day of Birth";
            DoctorDGV.Columns["DocGender"].HeaderText = "Gender";
            DoctorDGV.Columns["DocClass"].HeaderText = "Class";
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            if (MyGlobal.GlobalUserRole == 1)
            {
                UserPb.Visible = false;
                UserLb.Visible = false;
            }
            load();
        }

        void filter()
        {
            string query = "select * From DoctorTbl Where DocName like '%" + SearchTb.Text + "%'";
            MyDoctor Doc = new MyDoctor();

            DataSet ds = Doc.ShowDoctor(query);
            DoctorDGV.DataSource = ds.Tables[0];
        }


        int key = 0;

        private void DoctorDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DocNameTb.Text = DoctorDGV.SelectedRows[0].Cells[1].Value.ToString();
            DocPhoneTb.Text = DoctorDGV.SelectedRows[0].Cells[2].Value.ToString();
            AddressTb.Text = DoctorDGV.SelectedRows[0].Cells[3].Value.ToString();

            GenCb.SelectedItem = DoctorDGV.SelectedRows[0].Cells[5].Value.ToString();
            ClassCb.SelectedItem = DoctorDGV.SelectedRows[0].Cells[6].Value.ToString();
            if (DocNameTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(DoctorDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void DeleteBt_Click(object sender, EventArgs e)
        {
            MyDoctor Pat = new MyDoctor();
            if (key == 0)
            {
                MessageBox.Show("Select Doctor");
            }
            else
            {
                try
                {

                    string query = "delete from DoctorTbl where DocID=" + key + "";
                    Pat.DeleteDoctor(query);
                    MessageBox.Show("Doctor successfull Deleted");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateBt_Click(object sender, EventArgs e)
        {
            MyDoctor Pat = new MyDoctor();
            if (key == 0)
            {
                MessageBox.Show("Select Doctor");
            }
            else
            {
                try
                {

                    string query = "update DoctorTbl set DocName='" + DocNameTb.Text + "', DocPhone='" + DocPhoneTb.Text + "', DocAddress='" + AddressTb.Text + "', DocDOB='" + DOBDate.Value.Date + "',DocGender='" + GenCb.SelectedItem.ToString() + "', DocClass='" + ClassCb.SelectedItem.ToString() + "' where DocId=" + key + "";
                    if (!Pat.IsValidName(DocNameTb.Text))
                    {
                        MessageBox.Show("Invalid Name. Please enter only alphanumeric characters.");
                        return;
                    }
                    if (!Pat.IsValidPhoneNumber(DocPhoneTb.Text))
                    {
                        MessageBox.Show("Invalid PhoneNumber. Please enter only numeric characters.");
                        return;
                    }
                    int born_year = DOBDate.Value.Year;
                    int this_year = DateTime.Now.Year;
                    //  sv tu 10-100,  co the thay doi
                    if (((this_year - born_year) < 10))
                    {
                        MessageBox.Show("Too young to be a Doctor, LOL!!!", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else if (((this_year - born_year) > 100))
                    {
                        MessageBox.Show("Too old to be a Doctor, Boomer!!!", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Pat.UpdateDoctor(query);
                    MessageBox.Show("Doctor successfull Updated");
                    load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void DoctorDGV_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           PatientList SAC = new PatientList();

           
            SAC.DocNameTb.Text = DoctorDGV.CurrentRow.Cells[1].Value.ToString() ;

            //Xu ly Course xuong dong
            string empty = "";
            string corse = DoctorDGV.CurrentRow.Cells[7].Value.ToString();
            for (int i = 0; i < corse.Length; i++)
            {
                if (corse[i] == ',')
                {
                    empty += "                           ";
                }
                else
                {
                    empty += corse[i];
                }
            }
            SAC.PatientTb.Text = empty;

            SAC.Show();
        }
    }
}

