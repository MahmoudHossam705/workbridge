 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;

namespace WBP.Controllers
{
    public class FreelancerController : Controller
    {
        private readonly AppDbContext db;

        public FreelancerController(AppDbContext context)
        {
            db = context;
        }

        // ===== Freelancer Dashboard =====
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == null) return RedirectToAction("Login", "Account");

            var freelancerId = HttpContext.Session.GetInt32("FreelancerID");
            var clientId = HttpContext.Session.GetInt32("ClientID");

            Freelancer? currentFreelancer = null;
            if (freelancerId.HasValue)
            {
                currentFreelancer = db.Freelancers
                    .FirstOrDefault(f => f.FreelancerID == freelancerId.Value);
            }

            Client? currentClient = null;
            List<Job> clientJobs = new();
            if (clientId.HasValue)
            {
                currentClient = db.Clients
                    .Include(c => c.Client_Addresses)
                    .FirstOrDefault(c => c.ClientID == clientId.Value);

                clientJobs = db.Jobs
                    .Include(j => j.Proposals)
                    .Where(j => j.ClientID == clientId.Value)
                    .OrderByDescending(j => j.PostedDate ?? DateTime.MinValue)
                    .ThenByDescending(j => j.Job_ID)
                    .ToList();
            }

            int unreadCount = 0;
            if (freelancerId.HasValue || clientId.HasValue)
            {
                unreadCount = db.Notifications.Count(n =>
                    !n.Noti_IsRead &&
                    ((freelancerId.HasValue && n.FreelancerID == freelancerId.Value) ||
                     (clientId.HasValue && n.ClientID == clientId.Value)));
            }

            ViewBag.Role = role;
            ViewBag.FreelancerID = freelancerId;
            ViewBag.ClientID = clientId;
            ViewBag.CurrentClient = currentClient;
            ViewBag.ClientJobs = clientJobs;
            ViewBag.UnreadCount = unreadCount;

            return View("Freelancer", currentFreelancer);
        }

        // ===== AllFreelancer =====
        public IActionResult AllFreelancer()
        {
            var freelancers = db.Freelancers.ToList();
            return View(freelancers);
        }

        // ===== Add =====
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Freelancer freelancer)
        {
            if (ModelState.IsValid)
            {
                db.Freelancers.Add(freelancer);
                db.SaveChanges();
                return RedirectToAction("AllFreelancer");
            }
            return View(freelancer);
        }

        // ===== Details =====
        public IActionResult Details(int id)
        {
            var freelancer = db.Freelancers
                .Include(f => f.Freelancer_Phones)
                .Include(f => f.Freelancer_Skills)
                    .ThenInclude(fs => fs.Skill)
                .FirstOrDefault(f => f.FreelancerID == id);

            if (freelancer == null) return NotFound();
            return View(freelancer);
        }

        // ===== Edit (GET) =====
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var freelancer = db.Freelancers.FirstOrDefault(f => f.FreelancerID == id);
            if (freelancer == null) return NotFound();
            return View(freelancer);
        }

        // ===== Edit (POST) =====
        [HttpPost]
        public IActionResult Edit(Freelancer model)
        {
            ModelState.Remove("FR_Password");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = db.Freelancers.FirstOrDefault(f => f.FreelancerID == model.FreelancerID);
            if (existing == null) return NotFound();

            existing.FR_FirstName = model.FR_FirstName;
            existing.FR_LastName = model.FR_LastName;
            existing.Headline = model.Headline;
            existing.Location = model.Location;
            existing.YearsOfExp = model.YearsOfExp;
            existing.HourlyRate = model.HourlyRate;
            existing.Bio = model.Bio;
            existing.Education = model.Education;
            existing.GitHubURL = model.GitHubURL;
            existing.ProfileImage = model.ProfileImage;

            db.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // ===== Remove =====
        public IActionResult Remove(int id)
        {
            var freelancer = db.Freelancers.FirstOrDefault(f => f.FreelancerID == id);
            if (freelancer != null)
            {
                db.Freelancers.Remove(freelancer);
                db.SaveChanges();
            }
            return RedirectToAction("AllFreelancer");
        }

        // ===== Phones =====
        [HttpPost]
        public IActionResult AddPhone(int freelancerId, string phone)
        {
            var fp = new Freelancer_Phone
            {
                FreelancerID = freelancerId,
                Phone = phone
            };
            db.Freelancer_Phones.Add(fp);
            db.SaveChanges();
            return RedirectToAction("Details", new { id = freelancerId });
        }

        [HttpPost]
        public IActionResult RemovePhone(int freelancerId, string phone)
        {
            var fp = db.Freelancer_Phones.Find(freelancerId, phone);
            if (fp != null)
            {
                db.Freelancer_Phones.Remove(fp);
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = freelancerId });
        }

        // ===== Skills =====
        [HttpPost]
        public IActionResult AssignSkill(int freelancerId, int skillId)
        {
            var fs = new Freelancer_Skill
            {
                FreelancerID = freelancerId,
                SkillID = skillId
            };
            db.Freelancer_Skills.Add(fs);
            db.SaveChanges();
            return RedirectToAction("Details", new { id = freelancerId });
        }

        [HttpPost]
        public IActionResult RemoveSkill(int freelancerId, int skillId)
        {
            var fs = db.Freelancer_Skills.Find(freelancerId, skillId);
            if (fs != null)
            {
                db.Freelancer_Skills.Remove(fs);
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = freelancerId });
        }
    }
}