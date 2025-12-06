using BankApplication.WEB.Models;
using BankApplication.WEB.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BankApplication.WEB.Controllers
{
    public class BankAccountController : Controller
    {
        private readonly BankAccountRepository _repo = new BankAccountRepository();

        public ActionResult List()
        {
            var model = _repo.List();
            return View(model);
        }

        public ActionResult Details(int id, BankAccount? account)
        {
            if (_repo.Get(id) == null) return NotFound();
            return View(_repo.Get(id));
        }


        [HttpGet]
        public ActionResult Create() => View();

        [HttpPost]
        public ActionResult Create(BankAccount a)
        {
            if (!ModelState.IsValid) return View(a);
            _repo.OpenAccount(a);
            return RedirectToAction("List");
        }

        [HttpPost]
        public ActionResult Deposit(int AccountID, decimal amount)
        {
            _repo.UpdateBalance(AccountID, amount);
            return RedirectToAction("Details", new { id = AccountID });
        }

        [HttpPost]
        public ActionResult Withdraw(int AccountID, decimal amount)
        {
            _repo.UpdateBalance(AccountID, -amount);
            return RedirectToAction("Details", new {id = AccountID });
        }

        [HttpPost]
        public ActionResult Close(int id)
        {
            _repo.CloseAccount(id);
            return RedirectToAction("List");
        }
    }
}
