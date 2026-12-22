using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext db;

        public PaymentController(AppDbContext context)
        {
            db = context;
        }

        private void LoadContractsDropdown(int? selectedContractId = null)
        {
            var contracts = db.Contracts
                .Include(c => c.Proposal)
                    .ThenInclude(pr => pr!.Job)
                .OrderByDescending(c => c.ContractID)
                .ToList()
                .Select(c => new SelectListItem
                {
                    Value = c.ContractID.ToString(),
                    Text = BuildContractText(c),
                    Selected = selectedContractId.HasValue && c.ContractID == selectedContractId.Value
                })
                .ToList();

            ViewBag.Contracts = contracts;
            ViewBag.HasContracts = contracts.Count > 0;
        }

        private static string BuildContractText(Contract c)
        {
            var job = c.Proposal?.Job;
            var payerPart = job != null ? $" - {job.JobTitle} (Client #{job.ClientID})" : "";
            var amtPart = c.AgreedAmount.HasValue ? $" (${c.AgreedAmount.Value:0.##})" : "";
            return $"Contract #{c.ContractID}{payerPart}{amtPart}";
        }

        private void ValidateContractId(int contractId)
        {
            if (!db.Contracts.Any(c => c.ContractID == contractId))
            {
                if (!ModelState.ContainsKey("ContractID") || ModelState["ContractID"]!.Errors.Count == 0)
                {
                    ModelState.AddModelError("ContractID", "Selected contract does not exist.");
                }
            }
        }

        public IActionResult AllPayment()
        {
            var payments = db.Payments
                .Include(p => p.Contract)
                    .ThenInclude(c => c!.Proposal)
                        .ThenInclude(pr => pr!.Job)
                .OrderByDescending(p => p.PaymentDate ?? DateTime.MinValue)
                .ThenByDescending(p => p.PaymentID)
                .ToList();

            decimal totalPaid = 0m;
            decimal totalPending = 0m;
            decimal totalRefunded = 0m;
            string lastPayer = "—";

            foreach (var p in payments)
            {
                var amount = p.Pay_Amount ?? 0m;
                var st = (p.Pay_Status ?? "").Trim().ToLowerInvariant();

                if (st == "paid" || st == "completed" || st == "success")
                {
                    totalPaid += amount;
                    if (lastPayer == "—" && p.Contract?.Proposal?.Job != null)
                    {
                        lastPayer = $"Client #{p.Contract.Proposal.Job.ClientID}";
                    }
                }
                else if (st == "pending")
                {
                    totalPending += amount;
                }
                else if (st == "refunded")
                {
                    totalRefunded += amount;
                }
            }

            if (lastPayer == "—" && payments.Count > 0)
            {
                var firstJob = payments[0].Contract?.Proposal?.Job;
                if (firstJob != null)
                {
                    lastPayer = $"Client #{firstJob.ClientID}";
                }
            }

            ViewBag.TotalPaid = totalPaid;
            ViewBag.TotalPending = totalPending;
            ViewBag.TotalRefunded = totalRefunded;
            ViewBag.AccountBalance = totalPaid - totalRefunded;
            ViewBag.LastPayer = lastPayer;

            return View(payments);
        }

        [HttpGet]
        public IActionResult Add()
        {
            LoadContractsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Payment payment)
        {
            ValidateContractId(payment.ContractID);

            if (ModelState.IsValid)
            {
                payment.PaymentDate ??= DateTime.Now;

                try
                {
                    db.Payments.Add(payment);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(payment)
                        ?? NotificationHelper.ResolveFromContract(db, payment.ContractID, HttpContext.Session.GetInt32("FreelancerID"));

                    string amt = payment.Pay_Amount.HasValue ? $" (${payment.Pay_Amount.Value:0.##})" : "";
                    string st = !string.IsNullOrWhiteSpace(payment.Pay_Status) ? $" - {payment.Pay_Status}" : "";
                    string msg = $"Payment #{payment.PaymentID}{amt}{st} (Contract #{payment.ContractID})";

                    NotificationHelper.Create(db, targetFid, msg, "Payment");

                    return RedirectToAction("AllPayment");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadContractsDropdown(payment.ContractID);
            return View(payment);
        }

        public IActionResult Details(int id)
        {
            var payment = db.Payments
                .Include(p => p.Contract)
                    .ThenInclude(c => c!.Proposal)
                        .ThenInclude(pr => pr!.Job)
                .FirstOrDefault(p => p.PaymentID == id);

            if (payment == null) return NotFound();

            return View(payment);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var payment = db.Payments.FirstOrDefault(p => p.PaymentID == id);
            if (payment == null) return NotFound();

            LoadContractsDropdown(payment.ContractID);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Payment payment)
        {
            ValidateContractId(payment.ContractID);

            if (ModelState.IsValid)
            {
                try
                {
                    var oldPayment = db.Payments
                        .AsNoTracking()
                        .FirstOrDefault(p => p.PaymentID == payment.PaymentID);

                    db.Payments.Update(payment);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(payment)
                        ?? NotificationHelper.GetFreelancerId(oldPayment)
                        ?? NotificationHelper.ResolveFromContract(db, payment.ContractID, HttpContext.Session.GetInt32("FreelancerID"));

                    string amt = payment.Pay_Amount.HasValue ? $" (${payment.Pay_Amount.Value:0.##})" : "";
                    bool statusChanged = !string.IsNullOrWhiteSpace(payment.Pay_Status) &&
                                         !string.Equals(oldPayment?.Pay_Status, payment.Pay_Status, StringComparison.OrdinalIgnoreCase);

                    string msg = statusChanged
                        ? $"Payment #{payment.PaymentID} status changed to '{payment.Pay_Status}'{amt}"
                        : $"Payment #{payment.PaymentID} was updated{amt}";

                    NotificationHelper.Create(db, targetFid, msg, "Payment");

                    return RedirectToAction("AllPayment");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadContractsDropdown(payment.ContractID);
            return View(payment);
        }

        public IActionResult Remove(int id)
        {
            var payment = db.Payments.FirstOrDefault(p => p.PaymentID == id);
            if (payment == null) return NotFound();

            int? targetFid = NotificationHelper.GetFreelancerId(payment)
                ?? NotificationHelper.ResolveFromContract(db, payment.ContractID, HttpContext.Session.GetInt32("FreelancerID"));
            int paymentId = payment.PaymentID;
            string amt = payment.Pay_Amount.HasValue ? $" (${payment.Pay_Amount.Value:0.##})" : "";

            db.Payments.Remove(payment);
            db.SaveChanges();

            NotificationHelper.Create(db, targetFid, $"Payment #{paymentId}{amt} was removed", "Payment");

            return RedirectToAction("AllPayment");
        }
    }
}