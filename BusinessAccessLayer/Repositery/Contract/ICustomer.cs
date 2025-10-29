using CommonLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Repositery.Contract
{
    public interface ICustomer
    {
        public List<Customer> GetCustomers();
        Customer GetCustomer(int id);
        bool AddCustomer (Customer cusObj);
        bool UpdateCustomer (Customer cusObj);
        bool DeleteCustomer (int id);
    }
}
