using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{
    
    public class Message
    {

        [Key]
        public int MessageID { get; set; }

        public string? MSG_Content { get; set; }
        public DateTime? MSG_SentAt { get; set; }
        public bool MSG_IsRead { get; set; } = false;

        // Optional FK
        [ForeignKey("Notification")]
        public int? NotificationID { get; set; }
        public Notification? Notification { get; set; }

        // Sender / Receiver (Freelancer)
        [ForeignKey("SenderFreelancer")]
        public int? Sender_Freelancer_ID { get; set; }
        public Freelancer? SenderFreelancer { get; set; }

        [ForeignKey("ReceiverFreelancer")]
        public int? Receiver_Freelancer_ID { get; set; }
        public Freelancer? ReceiverFreelancer { get; set; }

        // Sender / Receiver (Client)
        [ForeignKey("SenderClient")]
        public int? Sender_Client_ID { get; set; }
        public Client? SenderClient { get; set; }

        [ForeignKey("ReceiverClient")]
        public int? Receiver_Client_ID { get; set; }
        public Client? ReceiverClient { get; set; }
    }
}
