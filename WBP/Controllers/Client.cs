using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;

namespace WBP.Controllers
{
    public class ClientController : Controller
    {
        private readonly AppDbContext db;

        public ClientController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult AllClient()
        {
            var clients = db.Clients.ToList();
            return View(clients);
        }

        [HttpGet]
        public IActionResult Add() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Client client)
        {
            if (ModelState.IsValid)
            {
                db.Clients.Add(client);
                db.SaveChanges();
                return RedirectToAction("AllClient");
            }
            return View(client);
        }

        public IActionResult Details(int? id)
        {
            int? targetId = id ?? HttpContext.Session.GetInt32("ClientID");
            if (!targetId.HasValue) return RedirectToAction("Login", "Account");

            var client = db.Clients
                .Include(c => c.Client_Addresses)
                .Include(c => c.Jobs)
                .FirstOrDefault(c => c.ClientID == targetId.Value);

            if (client == null) return NotFound();
            return View(client);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            int? targetId = id ?? myCid;
            if (!targetId.HasValue) return RedirectToAction("Login", "Account");

            if (myCid.HasValue && targetId.Value != myCid.Value)
                return RedirectToAction("Dashboard", "Freelancer", new { entity = "ClientProfile" });

            var client = db.Clients.FirstOrDefault(c => c.ClientID == targetId.Value);
            if (client == null) return NotFound();
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Client model)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (myCid.HasValue && model.ClientID != myCid.Value)
                return RedirectToAction("Dashboard", "Freelancer", new { entity = "ClientProfile" });

            ModelState.Remove(nameof(model.ClntPassword));
            ModelState.Remove(nameof(model.Verified));

            if (!ModelState.IsValid)
                return View(model);

            var existing = db.Clients.FirstOrDefault(c => c.ClientID == model.ClientID);
            if (existing == null) return NotFound();

            existing.C_FirstName = model.C_FirstName;
            existing.C_LastName = model.C_LastName;
            existing.ClntEmail = model.ClntEmail;
            existing.CompanyName = model.CompanyName;

            try
            {
                db.SaveChanges();
                TempData["Success"] = "Client profile updated.";
                return RedirectToAction("Dashboard", "Freelancer", new { entity = "ClientProfile" });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(model.ClntEmail), "This email is already in use.");
                return View(model);
            }
        }

        public IActionResult Remove(int id)
        {
            var client = db.Clients.FirstOrDefault(c => c.ClientID == id);
            if (client != null)
            {
                db.Clients.Remove(client);
                db.SaveChanges();
            }
            return RedirectToAction("AllClient");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAddress(int clientId, string address, bool returnToDashboard = false)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (myCid.HasValue) clientId = myCid.Value;

            var cleanAddress = (address ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(cleanAddress) &&
                !db.Client_Addresses.Any(x => x.ClientID == clientId && x.AddressCompany == cleanAddress))
            {
                db.Client_Addresses.Add(new Client_Address
                {
                    ClientID = clientId,
                    AddressCompany = cleanAddress
                });
                db.SaveChanges();
            }

            return returnToDashboard
                ? RedirectToAction("Dashboard", "Freelancer", new { entity = "ClientProfile" })
                : RedirectToAction("Details", new { id = clientId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveAddress(int clientId, string address, bool returnToDashboard = false)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (myCid.HasValue) clientId = myCid.Value;

            var ca = db.Client_Addresses.Find(clientId, address);
            if (ca != null)
            {
                db.Client_Addresses.Remove(ca);
                db.SaveChanges();
            }

            return returnToDashboard
                ? RedirectToAction("Dashboard", "Freelancer", new { entity = "ClientProfile" })
                : RedirectToAction("Details", new { id = clientId });
        }
    }
}