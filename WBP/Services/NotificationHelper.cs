using Microsoft.EntityFrameworkCore;
using WBP.Context;
using WBP.Models;

namespace WBP.Services
{
    public static class NotificationHelper
    {
        public static Notification? Create(
            AppDbContext db,
            int? freelancerId,
            string title,
            string type,
            int? clientId = null)
        {
            int? validFid = (freelancerId.HasValue && freelancerId.Value > 0 &&
                             db.Freelancers.Any(f => f.FreelancerID == freelancerId.Value))
                ? freelancerId.Value
                : null;

            int? validCid = (clientId.HasValue && clientId.Value > 0 &&
                             db.Clients.Any(c => c.ClientID == clientId.Value))
                ? clientId.Value
                : null;

            if (!validFid.HasValue && !validCid.HasValue)
                return null;

            string safeTitle = (title ?? "New Notification").Trim();
            if (safeTitle.Length > 100)
                safeTitle = safeTitle.Substring(0, 97) + "...";

            var noti = new Notification
            {
                FreelancerID = validFid,
                ClientID = validCid,
                Noti_Title = safeTitle,
                Noti_Type = type,
                Noti_IsRead = false,
                Noti_CreatedAt = DateTime.Now
            };

            try
            {
                db.Notifications.Add(noti);
                db.SaveChanges();
                return noti;
            }
            catch (DbUpdateException)
            {
                db.Entry(noti).State = EntityState.Detached;
                return null;
            }
        }

        public static Notification? CreateForClient(AppDbContext db, int? clientId, string title, string type)
        {
            return Create(db, null, title, type, clientId);
        }

        public static string Shorten(string? text, int maxLength = 40)
        {
            var s = (text ?? "").Trim().Replace("\r", " ").Replace("\n", " ");
            if (s.Length <= maxLength) return s;
            return s.Substring(0, maxLength - 3) + "...";
        }

        public static int? GetFreelancerId(object? obj) => TryGetIntProp(obj, "FreelancerID", "Freelancer_ID");

        public static string? GetStatus(object? obj) => TryGetStringProp(
            obj,
            "Prop_Status", "ProposalStatus",
            "Con_Status", "ContractStatus",
            "Pro_Status", "ProjectStatus",
            "Pay_Status", "Status");

        public static string? GetTitle(object? obj) => TryGetStringProp(obj, "Pro_Title", "ProjectTitle", "Title", "Name");
        public static int? GetRating(object? obj) => TryGetIntProp(obj, "Rating", "Rev_Rating", "ReviewRating", "Stars");

        public static int? ResolveFromContract(AppDbContext db, int contractId, int? fallbackFreelancerId)
        {
            if (contractId > 0)
            {
                var contract = db.Contracts.AsNoTracking()
                    .Include(c => c.Proposal)
                    .FirstOrDefault(c => c.ContractID == contractId);

                var fid = GetFreelancerId(contract) ?? GetFreelancerId(contract?.Proposal);
                if (fid.HasValue) return fid.Value;
            }
            return (fallbackFreelancerId.HasValue && fallbackFreelancerId.Value > 0) ? fallbackFreelancerId : null;
        }

        public static int? ResolveFromContractObject(AppDbContext db, Contract? contract, int? fallbackFreelancerId)
        {
            if (contract != null)
            {
                var fid = GetFreelancerId(contract) ?? GetFreelancerId(contract.Proposal);
                if (fid.HasValue) return fid.Value;

                var proposalId = TryGetIntProp(contract, "ProposalID", "Proposal_ID");
                if (proposalId.HasValue)
                {
                    var proposal = db.Proposals.AsNoTracking().FirstOrDefault(p => p.ProposalID == proposalId.Value);
                    var propFid = GetFreelancerId(proposal);
                    if (propFid.HasValue) return propFid.Value;
                }
            }
            return (fallbackFreelancerId.HasValue && fallbackFreelancerId.Value > 0) ? fallbackFreelancerId : null;
        }

        public static int? TryGetIntProp(object? obj, params string[] names)
        {
            if (obj == null) return null;
            var t = obj.GetType();
            foreach (var name in names)
            {
                var prop = t.GetProperty(name);
                if (prop == null) continue;
                var val = prop.GetValue(obj);
                if (val is int i && i > 0) return i;
            }
            return null;
        }

        public static string? TryGetStringProp(object? obj, params string[] names)
        {
            if (obj == null) return null;
            var t = obj.GetType();
            foreach (var name in names)
            {
                var prop = t.GetProperty(name);
                if (prop == null) continue;
                var val = prop.GetValue(obj)?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(val)) return val;
            }
            return null;
        }
    }
}