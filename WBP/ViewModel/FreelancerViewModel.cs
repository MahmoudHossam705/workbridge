
using WBP.Models;

namespace WBP.ViewModel
{
    public class FreelancerViewModel
    {
        public Freelancer Freelancer { get; set; }

        public List<Job> MatchedJobs { get; set; } = new();
        public List<Proposal> MyProposals { get; set; } = new();
        public List<Contract> Contracts { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
        public List<Message> Messages { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
        public List<Skill> AllSkills { get; set; } = new();

        // ===== KPIs (بتتحسب في الكنترولر) =====
        public decimal TotalEarnings { get; set; }
        public decimal LockedEscrow { get; set; }
        public int CompletedContracts { get; set; }
        public int ActiveContracts { get; set; }
        public int WeeklyProposals { get; set; }
        public int MonthlyProposals { get; set; }
        public int WeeklyMilestones { get; set; }
        public int MonthlyMilestones { get; set; }
        public double Rating { get; set; }
        public int UnreadMessages { get; set; }
    }
}
