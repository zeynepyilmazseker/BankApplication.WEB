using BankApplication.WEB.Models;
using BankApplication.WEB.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BankApplication.WEB.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerRepository _repo = new CustomerRepository();

        public ActionResult List()
        {
            var model = _repo.List();
            return View(model);
        }

        public ActionResult Details(int id)
        {
            var customer = _repo.Get(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpGet]
        public ActionResult Create() => View();

        [HttpPost]
        public ActionResult Create(Customer c)
        {
            if (!ModelState.IsValid) return View(c);
            _repo.AddCustomer(c);
            return RedirectToAction("List");
        }

        [HttpPost]
        public ActionResult Update(Customer c)
        {
            if (!ModelState.IsValid) return View("Details", c);
            _repo.UpdateCustomer(c);
            return RedirectToAction("Details", new { id = c.CustomerID });
        }
    }
}
