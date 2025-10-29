using BusinessAccessLayer.Repositery.Contract;
using Microsoft.AspNetCore.Mvc;

namespace ADO_Dot_Net.Controllers
{
    public class HomeController1 : Controller
    {
        private readonly ICustomer _cust;
        public HomeController1(ICustomer cust)
        {
            _cust = cust;
        }
        public IActionResult Index()
        {
            var customers =_cust.GetCustomers();
            return View();
        }
    }
}
