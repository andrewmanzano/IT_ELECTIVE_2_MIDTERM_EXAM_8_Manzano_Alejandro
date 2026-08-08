using Microsoft.AspNetCore.Mvc;
using Manzano_Conference_Attendee_Monitoring_System.Models;

namespace Manzano_Conference_Attendee_Monitoring_System.Controllers
{
    public class AttendeeController : Controller
    {
        public IActionResult Index(string searchKeyword)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var list = Data.Attendee;

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                var filtered = new List<Attendee>();
                foreach (var item in list)
                {
                    if ((item.TicketNumber != null && item.TicketNumber.ToLower().Contains(searchKeyword.ToLower())) ||
                        (item.FirstName != null && item.FirstName.ToLower().Contains(searchKeyword.ToLower())) ||
                        (item.LastName != null && item.LastName.ToLower().Contains(searchKeyword.ToLower())) ||
                        (item.Organization != null && item.Organization.ToLower().Contains(searchKeyword.ToLower())))
                    {
                        filtered.Add(item);
                    }
                }
                ViewBag.Search = searchKeyword;
                return View(filtered);
            }

            return View(list);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Attendee attendee)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                attendee.Id = Data.Attendee.Count + 1;
                attendee.CheckInTime = DateTime.Now;
                attendee.Status = "Present";

                Data.Attendee.Add(attendee);

                return RedirectToAction("Index");
            }

            return View(attendee);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Attendee attendee = null;
            foreach (var a in Data.Attendee)
            {
                if (a.Id == id)
                {
                    attendee = a;
                    break;
                }
            }

            if (attendee == null) return NotFound();

            return View(attendee);
        }

        [HttpPost]
        public IActionResult Edit(Attendee attendee)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                for (int i = 0; i < Data.Attendee.Count; i++)
                {
                    if (Data.Attendee[i].Id == attendee.Id)
                    {
                        Data.Attendee[i].TicketNumber = attendee.TicketNumber;
                        Data.Attendee[i].FirstName = attendee.FirstName;
                        Data.Attendee[i].LastName = attendee.LastName;
                        Data.Attendee[i].Organization = attendee.Organization;
                        Data.Attendee[i].ContactNumber = attendee.ContactNumber;
                        Data.Attendee[i].Email = attendee.Email;
                        Data.Attendee[i].EventName = attendee.EventName;
                        Data.Attendee[i].Notes = attendee.Notes;
                        break;
                    }
                }
                return RedirectToAction("Index");
            }

            return View(attendee);
        }

        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Attendee attendee = null;
            foreach (var a in Data.Attendee)
            {
                if (a.Id == id)
                {
                    attendee = a;
                    break;
                }
            }

            if (attendee == null) return NotFound();

            return View(attendee);
        }

        public IActionResult CheckOut(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Attendee attendee = null;
            foreach (var a in Data.Attendee)
            {
                if (a.Id == id)
                {
                    attendee = a;
                    break;
                }
            }

            if (attendee == null) return NotFound();

            return View(attendee);
        }

        [HttpPost]
        public IActionResult ConfirmCheckOut(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            foreach (var a in Data.Attendee)
            {
                if (a.Id == id)
                {
                    a.CheckOutTime = DateTime.Now;
                    a.Status = "Left Event";
                    break;
                }
            }

            return RedirectToAction("Index");
        }
    }
}