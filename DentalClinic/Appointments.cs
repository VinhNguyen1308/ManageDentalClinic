using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DentalClinic
{
    internal class Appointments
    {

        MY_DB mydb = new MY_DB();
        public void AddTreatment(string query)
        {
            SqlConnection Con = mydb.GetCon();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            Con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            Con.Close();
        }
        public void DeleteTreatment(string query)
        {
            SqlConnection Con = mydb.GetCon();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            Con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            Con.Close();
        }
        public void UpdateTreatment(string query)
        {
            SqlConnection Con = mydb.GetCon();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            Con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            Con.Close();
        }
        public DataSet ShowTreatment(string query)
        {
            SqlConnection Con = mydb.GetCon();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            cmd.CommandText = query;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            return ds;
        }
        public bool IsValidName(string name)
        {
            // Biểu thức chính quy để kiểm tra xem tên có chứa số hoặc kí tự đặc biệt không
            string pattern = @"^[a-zA-Z\s]+$"; // Chỉ chấp nhận các ký tự chữ và khoảng trắng

            // Kiểm tra sự khớp với biểu thức chính quy
            return Regex.IsMatch(name, pattern);
        }
        public bool IsValidPhoneNumber(string phoneNumber)
        {
            // Biểu thức chính quy để kiểm tra xem số điện thoại chỉ chứa các chữ số
            string pattern = @"^[0-9]+$"; // Chỉ chấp nhận các chữ số từ 0 đến 9

            // Kiểm tra sự khớp với biểu thức chính quy
            return Regex.IsMatch(phoneNumber, pattern);
        }


        public DataTable getDocByID(int id)
        {
            SqlCommand command = new SqlCommand("SELECT * FROM AppointmentTbl WHERE ApId = " + id, mydb.GetCon());
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
