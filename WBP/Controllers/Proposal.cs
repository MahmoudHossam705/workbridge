using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class ProposalController : Controller
    {
        private readonly AppDbContext db;

        public ProposalController(AppDbContext context)
        {
            db = context;
        }

        private void LoadJobsDropdown(int? selectedJobId = null)
        {
            var jobs = db.Jobs
                .Select(j => new
                {
                    j.Job_ID,
                    j.JobTitle,
                    j.JobBudget
                })
                .ToList()
                .Select(j => new SelectListItem
                {
                    Value = j.Job_ID.ToString(),
                    Text = j.JobBudget.HasValue
                        ? $"#{j.Job_ID} - {j.JobTitle} (${j.JobBudget.Value:0.##})"
                        : $"#{j.Job_ID} - {j.JobTitle}",
                    Selected = selectedJobId.HasValue && j.Job_ID == selectedJobId.Value
                })
                .ToList();

            ViewBag.Jobs = jobs;
            ViewBag.HasJobs = jobs.Count > 0;
        }

        private void ValidateJobId(int jobId)
        {
            if (!db.Jobs.Any(j => j.Job_ID == jobId))
            {
                if (!ModelState.ContainsKey("Job_ID") || ModelState["Job_ID"]!.Errors.Count == 0)
                {
                    ModelState.AddModelError("Job_ID", "Selected job does not exist.");
                }
            }
        }

        public IActionResult AllProposal()
        {
            var proposals = db.Proposals
                .Include(p => p.Job)
                .ToList();

            return View(proposals);
        }

        [HttpGet]
        public IActionResult Add()
        {
            LoadJobsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Proposal proposal)
        {
            ValidateJobId(proposal.Job_ID);

            if (ModelState.IsValid)
            {
                proposal.Submission_Date ??= DateTime.Now;

                try
                {
                    db.Proposals.Add(proposal);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(proposal)
                        ?? HttpContext.Session.GetInt32("FreelancerID");

                    var jobTitle = db.Jobs
                        .Where(j => j.Job_ID == proposal.Job_ID)
                        .Select(j => j.JobTitle)
                        .FirstOrDefault();

                    var msg = !string.IsNullOrWhiteSpace(jobTitle)
                        ? $"Proposal #{proposal.ProposalID} submitted for '{jobTitle}'"
                        : $"Proposal #{proposal.ProposalID} submitted";

                    NotificationHelper.Create(db, targetFid, msg, "Proposal");

                    return RedirectToAction("AllProposal");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadJobsDropdown(proposal.Job_ID);
            return View(proposal);
        }

        public IActionResult Details(int id)
        {
            var proposal = db.Proposals
                .Include(p => p.Job)
                .FirstOrDefault(p => p.ProposalID == id);

            if (proposal == null) return NotFound();

            return View(proposal);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var proposal = db.Proposals.FirstOrDefault(p => p.ProposalID == id);
            if (proposal == null) return NotFound();

            LoadJobsDropdown(proposal.Job_ID);
            return View(proposal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Proposal proposal)
        {
            ValidateJobId(proposal.Job_ID);

            if (ModelState.IsValid)
            {
                try
                {
                    var oldProposal = db.Proposals
                        .AsNoTracking()
                        .FirstOrDefault(p => p.ProposalID == proposal.ProposalID);

                    var oldStatus = NotificationHelper.GetStatus(oldProposal);
                    var newStatus = NotificationHelper.GetStatus(proposal);

                    db.Proposals.Update(proposal);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(proposal)
                        ?? NotificationHelper.GetFreelancerId(oldProposal)
                        ?? HttpContext.Session.GetInt32("FreelancerID");

                    var msg = !string.IsNullOrWhiteSpace(newStatus) &&
                              !string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase)
                        ? $"Proposal #{proposal.ProposalID} status changed to '{newStatus}'"
                        : $"Proposal #{proposal.ProposalID} was updated";

                    NotificationHelper.Create(db, targetFid, msg, "Proposal");

                    return RedirectToAction("AllProposal");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadJobsDropdown(proposal.Job_ID);
            return View(proposal);
        }

        public IActionResult Remove(int id)
        {
            var proposal = db.Proposals.FirstOrDefault(p => p.ProposalID == id);
            if (proposal == null) return NotFound();

            int? targetFid = NotificationHelper.GetFreelancerId(proposal)
                ?? HttpContext.Session.GetInt32("FreelancerID");
            int proposalId = proposal.ProposalID;

            db.Proposals.Remove(proposal);
            db.SaveChanges();

            NotificationHelper.Create(db, targetFid, $"Proposal #{proposalId} was removed", "Proposal");

            return RedirectToAction("AllProposal");
        }
    }
}