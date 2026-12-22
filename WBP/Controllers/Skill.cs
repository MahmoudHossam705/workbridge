using Microsoft.AspNetCore.Mvc;
using WBP.Context;
using WBP.Models;

namespace WBP.Controllers
{
    public class SkillController : Controller
    {
        AppDbContext db;

        public SkillController(AppDbContext context)
        {
            db = context;
        }

        // رقم الفريلانسر اللي عامل لوجين (فاضي لو كلاينت)
        int? CurrentFreelancerId => HttpContext.Session.GetInt32("FreelancerID");

        IActionResult GoHome() => RedirectToAction("Index", "Home");

        // السكيل بتاعت الفريلانسر الحالي بس
        Skill? FindMySkill(int id) =>
            db.Skills.FirstOrDefault(s => s.SkillID == id &&
                db.Set<Freelancer_Skill>().Any(fs => fs.SkillID == s.SkillID && fs.FreelancerID == CurrentFreelancerId));

        public IActionResult AllSkill()
        {
            if (CurrentFreelancerId == null) return GoHome();

            var skills = db.Skills
                .Where(s => db.Set<Freelancer_Skill>().Any(fs => fs.SkillID == s.SkillID && fs.FreelancerID == CurrentFreelancerId))
                .ToList();
            return View(skills);
        }

        [HttpGet]
        public IActionResult Add()
        {
            if (CurrentFreelancerId == null) return GoHome();
            return View();
        }

        [HttpPost]
        public IActionResult Add(Skill skill)
        {
            if (CurrentFreelancerId == null) return GoHome();
            if (!ModelState.IsValid) return View(skill);

            db.Skills.Add(skill);
            db.SaveChanges();

            // ربط السكيل بالفريلانسر
            db.Set<Freelancer_Skill>().Add(new Freelancer_Skill
            {
                FreelancerID = CurrentFreelancerId.Value,
                SkillID = skill.SkillID
            });
            db.SaveChanges();
            return RedirectToAction("AllSkill");
        }

        public IActionResult Details(int id)
        {
            if (CurrentFreelancerId == null) return GoHome();

            var skill = FindMySkill(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (CurrentFreelancerId == null) return GoHome();

            var skill = FindMySkill(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpPost]
        public IActionResult Edit(Skill model)
        {
            if (CurrentFreelancerId == null) return GoHome();

            var skill = FindMySkill(model.SkillID);
            if (skill == null) return NotFound();

            skill.NameSkill = model.NameSkill;
            skill.Category = model.Category;
            skill.Proficiency_level = model.Proficiency_level;
            db.SaveChanges();
            return RedirectToAction("AllSkill");
        }

        public IActionResult Remove(int id)
        {
            if (CurrentFreelancerId == null) return GoHome();

            var skill = FindMySkill(id);
            if (skill == null) return NotFound();

            var links = db.Set<Freelancer_Skill>().Where(fs => fs.SkillID == id);
            db.Set<Freelancer_Skill>().RemoveRange(links);
            db.Skills.Remove(skill);
            db.SaveChanges();
            return RedirectToAction("AllSkill");
        }
    }
}
