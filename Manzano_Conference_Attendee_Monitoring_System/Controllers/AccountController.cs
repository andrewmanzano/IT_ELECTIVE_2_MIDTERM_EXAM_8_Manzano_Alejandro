using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Manzano_Conference_Attendee_Monitoring_System.Models;

namespace Manzano_Conference_Attendee_Monitoring_System.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both username and password.";
                return View();
            }

            Account foundAccount = null;
            foreach (var acc in Data.Account)
            {
                if (acc.Username == username && acc.Password == password)
                {
                    foundAccount = acc;
                    break;
                }
            }

            if (foundAccount != null)
            {
                HttpContext.Session.SetString("Username", foundAccount.Username);
                HttpContext.Session.SetString("FullName", foundAccount.FirstName + " " + foundAccount.LastName);

                return RedirectToAction("Index", "Attendee");
            }

            ViewBag.Error = "Invalid username or password!";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Account account)
        {
            if (ModelState.IsValid)
            {
                foreach (var acc in Data.Account)
                {
                    if (acc.Username == account.Username)
                    {
                        ViewBag.Error = "Username already taken";
                        return View(account);
                    }
                }

                account.Id = Data.Account.Count + 1;
                Data.Account.Add(account);

                return RedirectToAction("Login");
            }

            return View(account);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}