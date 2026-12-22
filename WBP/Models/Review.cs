using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{
  
    public class Review
    {




        [Key]
        public int ReviewID { get; set; }

        public int? Rating { get; set; }
        public DateTime? Rev_CreatedAt { get; set; }
        public string? Comment { get; set; }

        // Optional FK
        [ForeignKey("Client")]
        public int ClientID { get; set; }
        public Client? Client { get; set; }

        // Optional FK
        [ForeignKey("Notification")]
        public int? NotificationID { get; set; }
        public Notification? Notification { get; set; }
    }
}