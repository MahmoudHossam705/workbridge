using Microsoft.AspNetCore.Mvc;
using WBP.Context;
using WBP.Controllers;
using WBP.Models;
using Microsoft.EntityFrameworkCore;

namespace WBP.Controllers
{
 
    public class MilestoneController : Controller
    {
        AppDbContext db;

        public MilestoneController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult AllMilestone()
        {
            var milestones = db.Milestones.ToList();
            return View(milestones);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Milestone milestone)
        {
            if (ModelState.IsValid)
            {
                db.Milestones.Add(milestone);
                db.SaveChanges();
                return RedirectToAction("AllMilestone");
            }

            return View(milestone);
        }

        public IActionResult Details(int id)
        {
            var milestone = db.Milestones
                .FirstOrDefault(m => m.MilestoneNo == id);

            return View(milestone);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var milestone = db.Milestones
                .FirstOrDefault(m => m.MilestoneNo == id);

            return View(milestone);
        }

        [HttpPost]
        public IActionResult Edit(Milestone milestone)
        {
            db.Milestones.Update(milestone);
            db.SaveChanges();
            return RedirectToAction("AllMilestone");
        }

        public IActionResult Remove(int id)
        {
            var milestone = db.Milestones
                .FirstOrDefault(m => m.MilestoneNo == id);

            db.Milestones.Remove(milestone);
            db.SaveChanges();
            return RedirectToAction("AllMilestone");
        }
    }
}