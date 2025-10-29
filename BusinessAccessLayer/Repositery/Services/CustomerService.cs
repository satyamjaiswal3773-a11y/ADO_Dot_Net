using BusinessAccessLayer.Repositery.Contract;
using CommonLayer.Models;
using DataAccessLayer.Operation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Repositery.Services
{
    public class CustomerService : ICustomer
    {
        public CustomerData _customerData;
        public CustomerService(CustomerData customerData)
        {
            _customerData = customerData;
        }
        public bool AddCustomer(Customer cusObj)
        {
            return _customerData.AddCustomer(cusObj);
        }

        public bool DeleteCustomer(int id)
        {
            return _customerData.DeleteCustomer(id);
        }

        public Customer GetCustomer(int id)
        {
           return _customerData.GetCustomer(id);
        }

        public List<Customer> GetCustomers()
        {
            return _customerData.GetCustomers();
        }

        public bool UpdateCustomer(Customer cusObj)
        {
            return _customerData.UpdateCustomer(cusObj);
        }
    }
}
