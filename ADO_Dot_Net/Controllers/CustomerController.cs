using BusinessAccessLayer.Repositery.Contract;
using CommonLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADO_Dot_Net.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomer _customer1;
        public CustomerController(ICustomer customer1)
        {
         _customer1 = customer1;   
        }
        public IActionResult Index()
        {
            var customers = _customer1.GetCustomers();
            return View(customers);
        }
        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(Customer cusObj)
        {
            bool b = _customer1.AddCustomer(cusObj);
            if (b != false)
            {
                TempData["insert"] = "<script>alert('Record Inserted');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["insert"] = "<script>alert('Record Not Inserted');</script>";
            }
            return View();
        }
        public IActionResult Details(int id)
        {
            var customer = _customer1.GetCustomer(id);
            return View(customer);
        }
        public IActionResult Edit(int id)
        {
            var customer = _customer1.GetCustomer(id);
            return View(customer);
        }
        [HttpPost]
        public IActionResult Edit(Customer cusObj)
        {
            bool b = _customer1.UpdateCustomer(cusObj);
            if (b != false)
            {
                TempData["Update"] = "<script>alert('Record Updated');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Update"] = "<script>alert('Record Not Updated');</script>";
            }
            return View();
        }
        public IActionResult Delete( int id)
        {
            bool b = _customer1.DeleteCustomer(id);
            if (b != false)
            {
                TempData["Delete"] = "<script>alert('Record Deleted');</script>";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Delete"] = "<script>alert('Record Deleted');</script>";
            }
            return View();
        }
    }
}
