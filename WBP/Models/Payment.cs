using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace WBP.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        public DateTime? PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal? Pay_Amount { get; set; }
        public string? Pay_Status { get; set; }

        // Many to One
        [ForeignKey("Contract")]
        public int ContractID { get; set; }
        public Contract? Contract { get; set; }

        // Optional FK
        [ForeignKey("Notification")]
        public int? NotificationID { get; set; }
        public Notification? Notification { get; set; }
    }
}
 