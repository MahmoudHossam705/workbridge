using Microsoft.AspNetCore.Mvc;
using WBP.Context;
using WBP.Models;
using WBP.ViewModel;

namespace WBP.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext db;

        public AccountController(AppDbContext context)
        {
            db = context;
        }

        // ================= LOGIN (GET) =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ================= LOGIN (POST) =================
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // 🚨 نتجاهل validation بتاع UserType (لأنه مش لازم في الـ Login)
            ModelState.Remove("UserType");

            if (ModelState.IsValid)
            {
                // ✅ البحث في الجدولين أوتوماتيك — بدون UserType
                var freelancer = db.Freelancers.FirstOrDefault(f =>
                    f.FR_Email == model.Email && f.FR_Password == model.Password);

                var client = db.Clients.FirstOrDefault(c =>
                    c.ClntEmail == model.Email && c.ClntPassword == model.Password);

                // لو مش موجود في أي جدول
                if (freelancer == null && client == null)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                // ===== حفظ الـ Session =====
                HttpContext.Session.SetString("UserEmail", model.Email);

                if (freelancer != null)
                    HttpContext.Session.SetInt32("FreelancerID", freelancer.FreelancerID);

                if (client != null)
                    HttpContext.Session.SetInt32("ClientID", client.ClientID);

                // حفظ الـ Role
                string role = (freelancer != null && client != null) ? "Both"
                            : (freelancer != null ? "Freelancer" : "Client");

                HttpContext.Session.SetString("Role", role);

                // التوجيه للـ Dashboard
                return RedirectToAction("Dashboard", "Freelancer");
            }

            return View(model);
        }

        // ================= REGISTER (GET) =================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ================= REGISTER (POST) =================
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // ✅ التأكد إن الإيميل مش متكرر قبل الحفظ
                if ((model.UserType == "Freelancer" || model.UserType == "Both") &&
                    db.Freelancers.Any(f => f.FR_Email == model.Email))
                {
                    ModelState.AddModelError("Email", "This email is already registered as a Freelancer.");
                    return View(model);
                }

                if ((model.UserType == "Client" || model.UserType == "Both") &&
                    db.Clients.Any(c => c.ClntEmail == model.Email))
                {
                    ModelState.AddModelError("Email", "This email is already registered as a Client.");
                    return View(model);
                }

                int? freelancerId = null;
                int? clientId = null;

                // إنشاء فريلانسر
                if (model.UserType == "Freelancer" || model.UserType == "Both")
                {
                    var newFreelancer = new Freelancer
                    {
                        FR_FirstName = model.FirstName,
                        FR_LastName = model.LastName,
                        FR_Email = model.Email,
                        FR_Password = model.Password,
                        YearsOfExp = model.YearsOfExp,
                        HourlyRate = model.HourlyRate,
                        RegistrationDate = DateTime.Now
                    };
                    db.Freelancers.Add(newFreelancer);
                    db.SaveChanges();
                    freelancerId = newFreelancer.FreelancerID;
                }

                // إنشاء كلاينت
                if (model.UserType == "Client" || model.UserType == "Both")
                {
                    var newClient = new Client
                    {
                        C_FirstName = model.FirstName,
                        C_LastName = model.LastName,
                        ClntEmail = model.Email,
                        ClntPassword = model.Password,
                        CompanyName = model.CompanyName,
                        Verified = false
                    };
                    db.Clients.Add(newClient);
                    db.SaveChanges();
                    clientId = newClient.ClientID;
                }

                // ===== Auto-Login =====
                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("Role", model.UserType);

                if (freelancerId.HasValue)
                    HttpContext.Session.SetInt32("FreelancerID", freelancerId.Value);

                if (clientId.HasValue)
                    HttpContext.Session.SetInt32("ClientID", clientId.Value);

                // ===== التوجيه للـ Dashboard مباشرة لأي حساب جديد =====
                if (freelancerId.HasValue || clientId.HasValue)
                {
                    return RedirectToAction("Dashboard", "Freelancer");
                }

                return RedirectToAction("Login");
            }

            return View(model);
        }

        // ================= LOGOUT =================
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}