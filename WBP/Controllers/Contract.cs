using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class ContractController : Controller
    {
        private readonly AppDbContext db;

        public ContractController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult AllContract()
        {
            var contracts = db.Contracts.ToList();
            return View(contracts);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Contract contract)
        {
            if (ModelState.IsValid)
            {
                db.Contracts.Add(contract);
                db.SaveChanges();

                int? targetFid = NotificationHelper.ResolveFromContractObject(
                    db, contract, HttpContext.Session.GetInt32("FreelancerID"));

                var msg = contract.AgreedAmount.HasValue
                    ? $"New contract #{contract.ContractID} created (${contract.AgreedAmount.Value:0.##})"
                    : $"New contract #{contract.ContractID} created";

                NotificationHelper.Create(db, targetFid, msg, "Contract");

                return RedirectToAction("AllContract");
            }

            return View(contract);
        }

        public IActionResult Details(int id)
        {
            var contract = db.Contracts.FirstOrDefault(c => c.ContractID == id);
            if (contract == null) return NotFound();

            return View(contract);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var contract = db.Contracts.FirstOrDefault(c => c.ContractID == id);
            if (contract == null) return NotFound();

            return View(contract);
        }

        [HttpPost]
        public IActionResult Edit(Contract contract)
        {
            var oldContract = db.Contracts
                .AsNoTracking()
                .FirstOrDefault(c => c.ContractID == contract.ContractID);

            var oldStatus = NotificationHelper.GetStatus(oldContract);
            var newStatus = NotificationHelper.GetStatus(contract);

            db.Contracts.Update(contract);
            db.SaveChanges();

            int? targetFid = NotificationHelper.ResolveFromContractObject(db, contract, null)
                ?? NotificationHelper.ResolveFromContractObject(db, oldContract, HttpContext.Session.GetInt32("FreelancerID"));

            var msg = !string.IsNullOrWhiteSpace(newStatus) &&
                      !string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase)
                ? $"Contract #{contract.ContractID} status changed to '{newStatus}'"
                : $"Contract #{contract.ContractID} was updated";

            NotificationHelper.Create(db, targetFid, msg, "Contract");

            return RedirectToAction("AllContract");
        }

        public IActionResult Remove(int id)
        {
            var contract = db.Contracts.FirstOrDefault(c => c.ContractID == id);
            if (contract == null) return NotFound();

            int? targetFid = NotificationHelper.ResolveFromContractObject(
                db, contract, HttpContext.Session.GetInt32("FreelancerID"));
            int contractId = contract.ContractID;

            db.Contracts.Remove(contract);
            db.SaveChanges();

            NotificationHelper.Create(db, targetFid, $"Contract #{contractId} was removed", "Contract");

            return RedirectToAction("AllContract");
        }
    }
}