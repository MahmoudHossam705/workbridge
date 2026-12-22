using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class ProjectController : Controller
    {
        private readonly AppDbContext db;

        public ProjectController(AppDbContext context)
        {
            db = context;
        }

        private void LoadContractsDropdown(int? selectedContractId = null)
        {
            var contractIds = db.Contracts
                .Select(c => c.ContractID)
                .ToList();

            var contracts = contractIds
                .Select(id => new SelectListItem
                {
                    Value = id.ToString(),
                    Text = $"Contract #{id}",
                    Selected = selectedContractId.HasValue && id == selectedContractId.Value
                })
                .ToList();

            ViewBag.Contracts = contracts;
            ViewBag.HasContracts = contracts.Count > 0;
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

        public IActionResult AllProject()
        {
            var projects = db.Projects.ToList();
            return View(projects);
        }

        [HttpGet]
        public IActionResult Add()
        {
            LoadContractsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Project project)
        {
            ValidateContractId(project.ContractID);

            if (ModelState.IsValid)
            {
                project.Pro_CreatedAt ??= DateTime.Now;

                try
                {
                    db.Projects.Add(project);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(project)
                        ?? NotificationHelper.ResolveFromContract(db, project.ContractID, HttpContext.Session.GetInt32("FreelancerID"));

                    var title = NotificationHelper.GetTitle(project);
                    var msg = !string.IsNullOrWhiteSpace(title)
                        ? $"Project '{title}' started (Contract #{project.ContractID})"
                        : $"New project #{project.ProjectID} created (Contract #{project.ContractID})";

                    NotificationHelper.Create(db, targetFid, msg, "Project");

                    return RedirectToAction("AllProject");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadContractsDropdown(project.ContractID);
            return View(project);
        }

        public IActionResult Details(int id)
        {
            var project = db.Projects.FirstOrDefault(p => p.ProjectID == id);
            if (project == null) return NotFound();

            return View(project);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var project = db.Projects.FirstOrDefault(p => p.ProjectID == id);
            if (project == null) return NotFound();

            LoadContractsDropdown(project.ContractID);
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Project project)
        {
            ValidateContractId(project.ContractID);

            if (ModelState.IsValid)
            {
                try
                {
                    var oldProject = db.Projects
                        .AsNoTracking()
                        .FirstOrDefault(p => p.ProjectID == project.ProjectID);

                    var oldStatus = NotificationHelper.GetStatus(oldProject);
                    var newStatus = NotificationHelper.GetStatus(project);

                    db.Projects.Update(project);
                    db.SaveChanges();

                    int? targetFid = NotificationHelper.GetFreelancerId(project)
                        ?? NotificationHelper.GetFreelancerId(oldProject)
                        ?? NotificationHelper.ResolveFromContract(db, project.ContractID, HttpContext.Session.GetInt32("FreelancerID"));

                    var msg = !string.IsNullOrWhiteSpace(newStatus) &&
                              !string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase)
                        ? $"Project #{project.ProjectID} status changed to '{newStatus}'"
                        : $"Project #{project.ProjectID} was updated";

                    NotificationHelper.Create(db, targetFid, msg, "Project");

                    return RedirectToAction("AllProject");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                }
            }

            LoadContractsDropdown(project.ContractID);
            return View(project);
        }

        public IActionResult Remove(int id)
        {
            var project = db.Projects.FirstOrDefault(p => p.ProjectID == id);
            if (project == null) return NotFound();

            int? targetFid = NotificationHelper.GetFreelancerId(project)
                ?? NotificationHelper.ResolveFromContract(db, project.ContractID, HttpContext.Session.GetInt32("FreelancerID"));
            int projectId = project.ProjectID;

            db.Projects.Remove(project);
            db.SaveChanges();

            NotificationHelper.Create(db, targetFid, $"Project #{projectId} was removed", "Project");

            return RedirectToAction("AllProject");
        }
    }
}