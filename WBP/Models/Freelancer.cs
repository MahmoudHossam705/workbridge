using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{
 
    public class Freelancer
    {

        [Key]
        public int FreelancerID { get; set; }

        [Required]
        [StringLength(100)]
        public string FR_FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FR_LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string FR_Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string FR_Password { get; set; } = string.Empty;

        public int? YearsOfExp { get; set; }
        public decimal? HourlyRate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? Bio { get; set; }

        [StringLength(255)]
        public string? ProfileImage { get; set; }

        [StringLength(150)]
        public string? Location { get; set; }

        [StringLength(150)]
        public string? Headline { get; set; }

        [StringLength(255)]
        public string? GitHubURL { get; set; }

        public string? Education { get; set; }

        // One to Many Multi valued
        public List<Freelancer_Phone> Freelancer_Phones { get; set; } = new List<Freelancer_Phone>();

        // Many to Many (through Freelancer_Skill) (Profile)
        public List<Freelancer_Skill> Freelancer_Skills { get; set; } = new List<Freelancer_Skill>();

        // One to Many
        public List<Notification> Notifications { get; set; } = new List<Notification>();

        // One to Many
        [InverseProperty("SenderFreelancer")]
        public List<Message> SentMessages { get; set; } = new List<Message>();

        [InverseProperty("ReceiverFreelancer")]
        public List<Message> ReceivedMessages { get; set; } = new List<Message>();
    }
}