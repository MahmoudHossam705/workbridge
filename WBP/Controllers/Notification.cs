using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;

namespace WBP.Controllers
{
    public class NotificationController : Controller
    {
        private readonly AppDbContext db;

        public NotificationController(AppDbContext context)
        {
            db = context;
        }

        public IActionResult AllNotification()
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");

            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            var notifications = db.Notifications
                .Where(n =>
                    (myFid.HasValue && n.FreelancerID == myFid.Value) ||
                    (myCid.HasValue && n.ClientID == myCid.Value))
                .OrderByDescending(n => n.Noti_CreatedAt ?? DateTime.MinValue)
                .ThenByDescending(n => n.NotificationID)
                .ToList();

            ViewBag.UnreadCount = notifications.Count(n => !n.Noti_IsRead);
            return View(notifications);
        }

        [HttpGet]
        public IActionResult UnreadCount()
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");

            if (!myFid.HasValue && !myCid.HasValue)
                return Json(new { count = 0 });

            int count = db.Notifications.Count(n =>
                !n.Noti_IsRead &&
                ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                 (myCid.HasValue && n.ClientID == myCid.Value)));

            return Json(new { count });
        }

        [HttpGet]
        public IActionResult Add() => RedirectToAction("AllNotification");

        public IActionResult Details(int id)
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (!myFid.HasValue && !myCid.HasValue) return RedirectToAction("Login", "Account");

            var notification = db.Notifications.FirstOrDefault(n =>
                n.NotificationID == id &&
                ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                 (myCid.HasValue && n.ClientID == myCid.Value)));

            if (notification == null) return NotFound();
            return View(notification);
        }

        public IActionResult MarkAsRead(int id)
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (!myFid.HasValue && !myCid.HasValue) return RedirectToAction("Login", "Account");

            var notification = db.Notifications.FirstOrDefault(n =>
                n.NotificationID == id &&
                ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                 (myCid.HasValue && n.ClientID == myCid.Value)));

            if (notification == null) return NotFound();

            if (!notification.Noti_IsRead)
            {
                notification.Noti_IsRead = true;
                notification.Noti_ReadAt = DateTime.Now;
                db.SaveChanges();
            }

            return RedirectToAction("AllNotification");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAllAsRead()
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (!myFid.HasValue && !myCid.HasValue) return RedirectToAction("Login", "Account");

            var unread = db.Notifications
                .Where(n => !n.Noti_IsRead &&
                    ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                     (myCid.HasValue && n.ClientID == myCid.Value)))
                .ToList();

            if (unread.Count > 0)
            {
                var now = DateTime.Now;
                foreach (var n in unread)
                {
                    n.Noti_IsRead = true;
                    n.Noti_ReadAt = now;
                }
                db.SaveChanges();
            }

            return RedirectToAction("AllNotification");
        }

        public IActionResult Remove(int id)
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (!myFid.HasValue && !myCid.HasValue) return RedirectToAction("Login", "Account");

            var notification = db.Notifications.FirstOrDefault(n =>
                n.NotificationID == id &&
                ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                 (myCid.HasValue && n.ClientID == myCid.Value)));

            if (notification == null) return NotFound();

            bool linkedToOther = db.Notifications.Any(n =>
                n.NotificationID == notification.NotificationID &&
                (n.Contracts.Any() || n.Payments.Any() || n.Reviews.Any()));

            if (linkedToOther)
            {
                TempData["Error"] = "Cannot delete this notification because it is linked to a contract, payment, or review.";
                return RedirectToAction("AllNotification");
            }

            var linkedMessages = db.Messages.Where(m => m.NotificationID == notification.NotificationID).ToList();
            if (linkedMessages.Count > 0)
            {
                foreach (var m in linkedMessages) m.NotificationID = null;
                db.SaveChanges();
            }

            try
            {
                db.Notifications.Remove(notification);
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Cannot delete this notification because it is linked to another record.";
            }

            return RedirectToAction("AllNotification");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearAll()
        {
            int? myFid = HttpContext.Session.GetInt32("FreelancerID");
            int? myCid = HttpContext.Session.GetInt32("ClientID");
            if (!myFid.HasValue && !myCid.HasValue) return RedirectToAction("Login", "Account");

            var total = db.Notifications.Count(n =>
                (myFid.HasValue && n.FreelancerID == myFid.Value) ||
                (myCid.HasValue && n.ClientID == myCid.Value));

            var removable = db.Notifications
                .Where(n =>
                    ((myFid.HasValue && n.FreelancerID == myFid.Value) ||
                     (myCid.HasValue && n.ClientID == myCid.Value)) &&
                    !n.Contracts.Any() && !n.Payments.Any() && !n.Reviews.Any())
                .ToList();

            if (removable.Count > 0)
            {
                var removableIds = removable.Select(n => n.NotificationID).ToList();
                var linkedMessages = db.Messages
                    .Where(m => m.NotificationID.HasValue && removableIds.Contains(m.NotificationID.Value))
                    .ToList();

                if (linkedMessages.Count > 0)
                {
                    foreach (var m in linkedMessages) m.NotificationID = null;
                    db.SaveChanges();
                }

                db.Notifications.RemoveRange(removable);
                db.SaveChanges();
            }

            if (removable.Count < total)
            {
                TempData["Error"] = "Some notifications are linked to contracts, payments, or reviews and could not be deleted.";
            }

            return RedirectToAction("AllNotification");
        }
    }
}