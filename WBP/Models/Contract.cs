using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WBP.Models
{
     
    public class Contract
    {

        [Key]
        public int ContractID { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? AgreedAmount { get; set; }
        public string? Con_Status { get; set; }
        public string? EscrowStatus { get; set; }

        // Optional FK
        [ForeignKey("Proposal")]
        public int ProposalID { get; set; }
        public Proposal? Proposal { get; set; }

        // Optional FK
        [ForeignKey("Notification")]
        public int? NotificationID { get; set; }
        public Notification? Notification { get; set; }

        // One to Many
        public List<Project> Projects { get; set; } = new List<Project>();

        // One to Many
        public List<Payment> Payments { get; set; } = new List<Payment>();
    }
}