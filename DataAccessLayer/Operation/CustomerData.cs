using CommonLayer.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DataAccessLayer.Operation
{
    public class CustomerData
    {
        public MyConnection _Connection;
        public CustomerData(MyConnection Connection)
        {
            _Connection = Connection;
        }
        public List<Customer> GetCustomers()
        {
            List<Customer> list = new List<Customer>();
            if (_Connection.conn.State == ConnectionState.Closed)
            {
                _Connection.conn.Open();
            }
            SqlCommand cmd = new SqlCommand("Select * from ADO_Table",_Connection.conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Customer cus = new Customer();
                cus.Cid = (int)dr["Id"];
                cus.Name = (string)dr["Name"];
                cus.Age = (int)dr["Age"];
                cus.MobileNumber = (string)dr["MobileNumber"];
                cus.Adderess = (string)dr["Address"];
                list.Add(cus);
            }
            _Connection.conn.Close();
            return list;
        }
        public bool AddCustomer(Customer cusObj)
        {
            if (_Connection.conn.State == ConnectionState.Closed)
            {
                _Connection.conn.Open();
            }
            SqlCommand cmd = new SqlCommand("INSERT INTO ADO_Table (Name, Age, MobileNumber,Address) VALUES (@Name, @Age, @MobileNumber,@Address)", _Connection.conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Name", cusObj.Name);
            cmd.Parameters.AddWithValue("@Age", cusObj.Age);
            cmd.Parameters.AddWithValue("@MobileNumber", cusObj.MobileNumber);
            cmd.Parameters.AddWithValue("@Address", cusObj.Adderess);
            int n = cmd.ExecuteNonQuery();
            _Connection.conn.Close();
            if (n != 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public Customer GetCustomer(int id)
        {
            if (_Connection.conn.State == ConnectionState.Closed)
            {
                _Connection.conn.Open();
            }
            SqlCommand cmd = new SqlCommand("Select * from ADO_Table Where id=@Id", _Connection.conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Id", id);
            SqlDataReader dr = cmd.ExecuteReader();
            Customer cus = new Customer();
            while (dr.Read())
            {
                cus.Cid = (int)dr["Id"];
                cus.Name = (string)dr["Name"];
                cus.Age = (int)dr["Age"];
                cus.MobileNumber = (string)dr["MobileNumber"];
                cus.Adderess = (string)dr["Address"];
            }
            _Connection.conn.Close();
            return cus;
        }

        public bool UpdateCustomer(Customer cusObj)
        {
            if (_Connection.conn.State == ConnectionState.Closed)
            {
                _Connection.conn.Open();
            }
            SqlCommand cmd = new SqlCommand("Update ADO_Table Set Name=@Name,Age=@Age,MobileNumber=@MobileNumber,Address=@Address Where id =@Id",_Connection.conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Id",cusObj.Cid);
            cmd.Parameters.AddWithValue("@Name",cusObj.Name);
            cmd.Parameters.AddWithValue("@Age",cusObj.Age);
            cmd.Parameters.AddWithValue("@MobileNumber",cusObj.MobileNumber);
            cmd.Parameters.AddWithValue("@Address",cusObj.Adderess);
            int n = cmd.ExecuteNonQuery();
            _Connection.conn.Close();
            if (n != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool DeleteCustomer(int id)
        {
            if (_Connection.conn.State == ConnectionState.Closed)
            {
                _Connection.conn.Open();
            }
            SqlCommand cmd = new SqlCommand("Delete FROM ADO_Table Where id=@Id ", _Connection.conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Id",id);
            int n = cmd.ExecuteNonQuery();
            if (n != 0)
            {
                return true ;
            }
            else
            {
                return false;
            }
        }
    }
}
