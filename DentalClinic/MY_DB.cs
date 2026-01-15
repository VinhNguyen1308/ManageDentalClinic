using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Configuration;



namespace DentalClinic
{
    internal class MY_DB
    {       
        

        // get the connection
        public SqlConnection GetCon()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString =(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DentalDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
            return con;
        }


        //// open the connection
        //public void openCon()
        //{
        //    if ((con.State == ConnectionState.Closed))
        //    {
        //        con.Open();
        //    }
        //}


        //// close the connection
        //public void closeCon()
        //{
        //    if ((con.State == ConnectionState.Open))
        //    {
        //        con.Close();
        //    }
        //}

    }
}
