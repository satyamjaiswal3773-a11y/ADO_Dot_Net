using CommonLayer.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Operation
{
    public class MyConnection
    {
        public SqlConnection conn;
        public MyConnection()
        {
            conn = new SqlConnection(MyConnect.MyConnectionString);
        }
    }
}
