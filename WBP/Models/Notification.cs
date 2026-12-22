using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WBP.Models
{
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }

        public string? Noti_Type { get; set; }
        public bool Noti_IsRead { get; set; } = false;
        public DateTime? Noti_CreatedAt { get; set; }
        public DateTime? Noti_ReadAt { get; set; }
        public string? Noti_Title { get; set; }

        // Many to One (Optional - Freelancer)
        [ForeignKey("Freelancer")]
        public int? FreelancerID { get; set; }
        public Freelancer? Freelancer { get; set; }

        // Many to One (Optional - Client)
        [ForeignKey("Client")]
        public int? ClientID { get; set; }
        public Client? Client { get; set; }

        // One to Many
        public List<Contract> Contracts { get; set; } = new List<Contract>();
        public List<Payment> Payments { get; set; } = new List<Payment>();
        public List<Message> Messages { get; set; } = new List<Message>();
        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}