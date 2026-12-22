using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class JobController : Controller
    {
        private readonly AppDbContext db;

        public JobController(AppDbContext context)
        {
            db = context;
        }

        private int? GetCurrentFreelancerId(int? freelancerId = null)
        {
            if (freelancerId.HasValue)
                return freelancerId.Value;

            var sessionFid = HttpContext.Session.GetInt32("FreelancerID");
            if (sessionFid.HasValue)
                return sessionFid.Value;

            var email = HttpContext.Session.GetString("UserEmail");
            if (!string.IsNullOrEmpty(email))
            {
                var freelancer = db.Freelancers.FirstOrDefault(f => f.FR_Email == email);
                if (freelancer != null)
                    return freelancer.FreelancerID;
            }

            return null;
        }

        public IActionResult AllJob(int? freelancerId = null, bool mine = false)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            string role = HttpContext.Session.GetString("Role") ?? "";

            ViewBag.CurrentFreelancerId = GetCurrentFreelancerId(freelancerId);
            ViewBag.CurrentClientId = myCid;
            ViewBag.Role = role;
            ViewBag.ShowingMine = mine;

            var query = db.Jobs
                .Include(j => j.Client)
                .Include(j => j.JOB_SKILLs).ThenInclude(js => js.Skill)
                .Include(j => j.Proposals)
                .AsQueryable();

            if (mine && myCid.HasValue)
                query = query.Where(j => j.ClientID == myCid.Value);

            var jobs = query
                .OrderByDescending(j => j.PostedDate ?? DateTime.MinValue)
                .ThenByDescending(j => j.Job_ID)
                .ToList();

            return View(jobs);
        }

        [HttpGet]
        public IActionResult Add()
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            string role = HttpContext.Session.GetString("Role") ?? "";

            if (!myCid.HasValue && !myFid.HasValue)
                return RedirectToAction("Login", "Account");

            if (role == "Freelancer" && !myCid.HasValue)
            {
                TempData["Error"] = "Only clients can post new jobs.";
                return RedirectToAction("AllJob");
            }

            ViewBag.CurrentClientId = myCid;
            ViewBag.Clients = db.Clients.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Job job)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            string role = HttpContext.Session.GetString("Role") ?? "";

            if (!myCid.HasValue && !myFid.HasValue)
                return RedirectToAction("Login", "Account");

            if (role == "Freelancer" && !myCid.HasValue)
            {
                TempData["Error"] = "Only clients can post new jobs.";
                return RedirectToAction("AllJob");
            }

            if (myCid.HasValue)
            {
                job.ClientID = myCid.Value;
                ModelState.Remove(nameof(job.ClientID));
            }
            ModelState.Remove(nameof(job.Client));

            if (!db.Clients.Any(c => c.ClientID == job.ClientID))
                ModelState.AddModelError(nameof(job.ClientID), "Valid client account is required.");

            if (ModelState.IsValid)
            {
                job.PostedDate ??= DateTime.Now;
                db.Jobs.Add(job);
                db.SaveChanges();

                NotificationHelper.CreateForClient(
                    db,
                    job.ClientID,
                    $"Job '{NotificationHelper.Shorten(job.JobTitle, 40)}' posted successfully",
                    "Job");

                TempData["Success"] = "Job posted successfully! Freelancers can now select it and submit proposals.";
                return RedirectToAction("AllJob");
            }

            ViewBag.CurrentClientId = myCid;
            ViewBag.Clients = db.Clients.ToList();
            return View(job);
        }

        public IActionResult Details(int id)
        {
            var job = db.Jobs
                .Include(j => j.Client)
                .Include(j => j.JOB_SKILLs).ThenInclude(js => js.Skill)
                .Include(j => j.Proposals)
                .FirstOrDefault(j => j.Job_ID == id);

            if (job == null)
                return NotFound();

            ViewBag.CurrentClientId = HttpContext.Session.GetInt32("ClientID");
            return View(job);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            var job = db.Jobs.FirstOrDefault(j => j.Job_ID == id);
            if (job == null) return NotFound();

            if (myCid.HasValue && job.ClientID != myCid.Value)
            {
                TempData["Error"] = "You can only edit your own jobs.";
                return RedirectToAction("AllJob");
            }

            ViewBag.CurrentClientId = myCid;
            ViewBag.Clients = db.Clients.ToList();
            return View(job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Job job)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            var existing = db.Jobs.FirstOrDefault(j => j.Job_ID == job.Job_ID);
            if (existing == null) return NotFound();

            if (myCid.HasValue && existing.ClientID != myCid.Value)
            {
                TempData["Error"] = "You can only edit your own jobs.";
                return RedirectToAction("AllJob");
            }

            ModelState.Remove(nameof(job.ClientID));
            ModelState.Remove(nameof(job.Client));

            if (ModelState.IsValid)
            {
                existing.JobTitle = job.JobTitle;
                existing.JobBudget = job.JobBudget;
                existing.JobDeadline = job.JobDeadline;
                existing.JobType = job.JobType;
                db.SaveChanges();

                TempData["Success"] = "Job updated successfully.";
                return RedirectToAction("AllJob");
            }

            ViewBag.CurrentClientId = myCid;
            ViewBag.Clients = db.Clients.ToList();
            return View(job);
        }

        public IActionResult Remove(int id)
        {
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            var job = db.Jobs.FirstOrDefault(j => j.Job_ID == id);
            if (job == null) return RedirectToAction("AllJob");

            if (myCid.HasValue && job.ClientID != myCid.Value)
            {
                TempData["Error"] = "You can only delete your own jobs.";
                return RedirectToAction("AllJob");
            }

            try
            {
                db.Jobs.Remove(job);
                db.SaveChanges();
                TempData["Success"] = "Job removed.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Cannot delete this job because it already has proposals linked to it.";
            }

            return RedirectToAction("AllJob");
        }

        [HttpPost]
        public IActionResult AssignSkill(int jobId, int skillId)
        {
            bool exists = db.Job_Skills.Any(x => x.Job_ID == jobId && x.SkillID == skillId);
            if (!exists)
            {
                db.Job_Skills.Add(new JOB_SKILL { Job_ID = jobId, SkillID = skillId });
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = jobId });
        }

        [HttpPost]
        public IActionResult RemoveSkill(int jobId, int skillId)
        {
            var js = db.Job_Skills.Find(jobId, skillId);
            if (js != null)
            {
                db.Job_Skills.Remove(js);
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = jobId });
        }
    }
}