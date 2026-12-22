using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;
using WBP.Services;

namespace WBP.Controllers
{
    public class MessageController : Controller
    {
        private readonly AppDbContext db;

        public MessageController(AppDbContext context)
        {
            db = context;
        }

        private (int? FreelancerId, int? ClientId, string Role, string SenderLabel) GetCurrentSender()
        {
            int? fid = HttpContext.Session.GetInt32("FreelancerID");
            int? cid = HttpContext.Session.GetInt32("ClientID");
            string role = HttpContext.Session.GetString("Role") ?? "";

            string label = "";
            if ((role == "Freelancer" || role == "Both") && fid.HasValue)
                label = $"Freelancer #{fid.Value}";
            else if (role == "Client" && cid.HasValue)
                label = $"Client #{cid.Value}";
            else if (fid.HasValue)
                label = $"Freelancer #{fid.Value}";
            else if (cid.HasValue)
                label = $"Client #{cid.Value}";

            return (fid, cid, role, label);
        }

        private static void ApplyCurrentSender(Message message, int? myFid, int? myCid, string role)
        {
            message.Sender_Freelancer_ID = null;
            message.Sender_Client_ID = null;

            if ((role == "Freelancer" || role == "Both") && myFid.HasValue)
                message.Sender_Freelancer_ID = myFid.Value;
            else if (role == "Client" && myCid.HasValue)
                message.Sender_Client_ID = myCid.Value;
            else if (myFid.HasValue)
                message.Sender_Freelancer_ID = myFid.Value;
            else if (myCid.HasValue)
                message.Sender_Client_ID = myCid.Value;
        }

        private static string GetPartnerKey(Message m, int? myFid, int? myCid)
        {
            bool sentByMe =
                (myFid.HasValue && m.Sender_Freelancer_ID == myFid.Value) ||
                (myCid.HasValue && m.Sender_Client_ID == myCid.Value);

            if (sentByMe)
            {
                if (m.Receiver_Client_ID.HasValue && m.Receiver_Client_ID.Value > 0) return $"C:{m.Receiver_Client_ID.Value}";
                if (m.Receiver_Freelancer_ID.HasValue && m.Receiver_Freelancer_ID.Value > 0) return $"F:{m.Receiver_Freelancer_ID.Value}";
            }
            else
            {
                if (m.Sender_Client_ID.HasValue && m.Sender_Client_ID.Value > 0) return $"C:{m.Sender_Client_ID.Value}";
                if (m.Sender_Freelancer_ID.HasValue && m.Sender_Freelancer_ID.Value > 0) return $"F:{m.Sender_Freelancer_ID.Value}";
            }

            if (m.Receiver_Client_ID.HasValue && m.Receiver_Client_ID.Value > 0) return $"C:{m.Receiver_Client_ID.Value}";
            if (m.Sender_Client_ID.HasValue && m.Sender_Client_ID.Value > 0) return $"C:{m.Sender_Client_ID.Value}";
            if (m.Receiver_Freelancer_ID.HasValue && m.Receiver_Freelancer_ID.Value > 0) return $"F:{m.Receiver_Freelancer_ID.Value}";
            if (m.Sender_Freelancer_ID.HasValue && m.Sender_Freelancer_ID.Value > 0) return $"F:{m.Sender_Freelancer_ID.Value}";
            return "G:0";
        }

        private static (string Type, int Id) ParsePartnerKey(string? key)
        {
            if (string.IsNullOrWhiteSpace(key)) return ("", 0);
            var parts = key.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[1], out int id) && id > 0)
                return (parts[0].ToUpperInvariant(), id);
            return ("", 0);
        }

        private void LoadReceivers(int? myFid, int? myCid)
        {
            var clientIds = db.Clients
                .Select(c => c.ClientID)
                .OrderBy(id => id)
                .ToList()
                .Where(id => !myCid.HasValue || id != myCid.Value)
                .ToList();

            var freelancerIds = db.Freelancers
                .Select(f => f.FreelancerID)
                .OrderBy(id => id)
                .ToList()
                .Where(id => !myFid.HasValue || id != myFid.Value)
                .ToList();

            var allReceivers = new List<SelectListItem>();
            allReceivers.AddRange(clientIds.Select(id => new SelectListItem
            {
                Value = $"C:{id}",
                Text = $"Client #{id}"
            }));
            allReceivers.AddRange(freelancerIds.Select(id => new SelectListItem
            {
                Value = $"F:{id}",
                Text = $"Freelancer #{id}"
            }));

            ViewBag.Receivers = allReceivers;
            ViewBag.HasReceivers = allReceivers.Count > 0;
        }

        private void NotifyMessageReceiver(Message message, string senderLabel)
        {
            var preview = NotificationHelper.Shorten(message.MSG_Content, 40);
            var title = string.IsNullOrEmpty(preview)
                ? $"New message from {senderLabel}"
                : $"New message from {senderLabel}: {preview}";

            Notification? noti = null;
            if (message.Receiver_Freelancer_ID.HasValue && message.Receiver_Freelancer_ID.Value > 0)
                noti = NotificationHelper.Create(db, message.Receiver_Freelancer_ID.Value, title, "Message");
            else if (message.Receiver_Client_ID.HasValue && message.Receiver_Client_ID.Value > 0)
                noti = NotificationHelper.CreateForClient(db, message.Receiver_Client_ID.Value, title, "Message");

            if (noti != null)
            {
                message.NotificationID = noti.NotificationID;
                db.SaveChanges();
            }
        }

        public IActionResult AllMessage(string? partnerKey = null, int? clientId = null)
        {
            var (myFid, myCid, _, senderLabel) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(partnerKey) && clientId.HasValue && clientId.Value > 0)
                partnerKey = $"C:{clientId.Value}";

            var messages = db.Messages
                .Where(m =>
                    (myFid.HasValue && (m.Sender_Freelancer_ID == myFid.Value || m.Receiver_Freelancer_ID == myFid.Value)) ||
                    (myCid.HasValue && (m.Sender_Client_ID == myCid.Value || m.Receiver_Client_ID == myCid.Value)))
                .OrderBy(m => m.MSG_SentAt ?? DateTime.MinValue)
                .ThenBy(m => m.MessageID)
                .ToList();

            string? activePartnerKey = null;
            if (!string.IsNullOrWhiteSpace(partnerKey))
            {
                var (pType, pId) = ParsePartnerKey(partnerKey);
                bool validPartner =
                    (pType == "C" && db.Clients.Any(c => c.ClientID == pId)) ||
                    (pType == "F" && db.Freelancers.Any(f => f.FreelancerID == pId));

                if (validPartner)
                {
                    activePartnerKey = $"{pType}:{pId}";

                    var unreadIncoming = messages
                        .Where(m => GetPartnerKey(m, myFid, myCid) == activePartnerKey &&
                                    !((myFid.HasValue && m.Sender_Freelancer_ID == myFid.Value) ||
                                      (myCid.HasValue && m.Sender_Client_ID == myCid.Value)) &&
                                    !m.MSG_IsRead)
                        .ToList();

                    if (unreadIncoming.Count > 0)
                    {
                        foreach (var m in unreadIncoming) m.MSG_IsRead = true;
                        db.SaveChanges();
                    }
                }
            }
            else if (messages.Count > 0)
            {
                activePartnerKey = GetPartnerKey(messages.Last(), myFid, myCid);
            }

            ViewBag.ActivePartnerKey = activePartnerKey;
            ViewBag.CurrentFreelancerId = myFid;
            ViewBag.CurrentClientId = myCid;
            ViewBag.CurrentSenderLabel = senderLabel;
            LoadReceivers(myFid, myCid);

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Send(string partnerKey, string content)
        {
            var (myFid, myCid, role, senderLabel) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            var (pType, pId) = ParsePartnerKey(partnerKey);
            if (pId <= 0 || (pType != "C" && pType != "F"))
            {
                TempData["Error"] = "Please select a valid recipient before sending a message.";
                return RedirectToAction("AllMessage");
            }

            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("AllMessage", new { partnerKey });

            if ((pType == "C" && !db.Clients.Any(c => c.ClientID == pId)) ||
                (pType == "F" && !db.Freelancers.Any(f => f.FreelancerID == pId)))
            {
                TempData["Error"] = "Selected recipient does not exist.";
                return RedirectToAction("AllMessage");
            }

            var message = new Message
            {
                MSG_Content = content.Trim(),
                MSG_SentAt = DateTime.Now,
                MSG_IsRead = false
            };

            ApplyCurrentSender(message, myFid, myCid, role);

            if (pType == "C")
                message.Receiver_Client_ID = pId;
            else
                message.Receiver_Freelancer_ID = pId;

            try
            {
                db.Messages.Add(message);
                db.SaveChanges();
                NotifyMessageReceiver(message, senderLabel);
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
            }

            return RedirectToAction("AllMessage", new { partnerKey = $"{pType}:{pId}" });
        }

        [HttpGet]
        public IActionResult Add()
        {
            return RedirectToAction("AllMessage");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Message message)
        {
            var (myFid, myCid, role, senderLabel) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            ModelState.Remove(nameof(message.Sender_Client_ID));
            ModelState.Remove(nameof(message.Sender_Freelancer_ID));
            ApplyCurrentSender(message, myFid, myCid, role);

            if (string.IsNullOrWhiteSpace(message.MSG_Content))
                return RedirectToAction("AllMessage");

            if (!message.Receiver_Client_ID.HasValue && !message.Receiver_Freelancer_ID.HasValue)
            {
                TempData["Error"] = "Please select a recipient.";
                return RedirectToAction("AllMessage");
            }

            message.MSG_SentAt = DateTime.Now;
            message.MSG_IsRead = false;

            try
            {
                db.Messages.Add(message);
                db.SaveChanges();
                NotifyMessageReceiver(message, senderLabel);
                var pk = GetPartnerKey(message, myFid, myCid);
                return RedirectToAction("AllMessage", new { partnerKey = pk });
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                return RedirectToAction("AllMessage");
            }
        }

        public IActionResult Details(int id)
        {
            var (myFid, myCid, _, _) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            var message = db.Messages.FirstOrDefault(m => m.MessageID == id);
            if (message == null) return NotFound();

            bool isMine =
                (myFid.HasValue && (message.Sender_Freelancer_ID == myFid.Value || message.Receiver_Freelancer_ID == myFid.Value)) ||
                (myCid.HasValue && (message.Sender_Client_ID == myCid.Value || message.Receiver_Client_ID == myCid.Value));
            if (!isMine) return RedirectToAction("AllMessage");

            return View(message);
        }

        public IActionResult Remove(int id, string? partnerKey = null)
        {
            var (myFid, myCid, _, _) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            var message = db.Messages.FirstOrDefault(m => m.MessageID == id);
            if (message == null) return NotFound();

            bool isMine =
                (myFid.HasValue && (message.Sender_Freelancer_ID == myFid.Value || message.Receiver_Freelancer_ID == myFid.Value)) ||
                (myCid.HasValue && (message.Sender_Client_ID == myCid.Value || message.Receiver_Client_ID == myCid.Value));
            if (!isMine) return RedirectToAction("AllMessage");

            var backKey = partnerKey ?? GetPartnerKey(message, myFid, myCid);
            db.Messages.Remove(message);
            db.SaveChanges();

            return RedirectToAction("AllMessage", new { partnerKey = backKey });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveConversation(string partnerKey)
        {
            var (myFid, myCid, _, _) = GetCurrentSender();
            if (!myFid.HasValue && !myCid.HasValue)
                return RedirectToAction("Login", "Account");

            var toDelete = db.Messages
                .Where(m =>
                    (myFid.HasValue && (m.Sender_Freelancer_ID == myFid.Value || m.Receiver_Freelancer_ID == myFid.Value)) ||
                    (myCid.HasValue && (m.Sender_Client_ID == myCid.Value || m.Receiver_Client_ID == myCid.Value)))
                .ToList()
                .Where(m => GetPartnerKey(m, myFid, myCid) == partnerKey)
                .ToList();

            if (toDelete.Count > 0)
            {
                db.Messages.RemoveRange(toDelete);
                db.SaveChanges();
            }

            return RedirectToAction("AllMessage");
        }
    }
}