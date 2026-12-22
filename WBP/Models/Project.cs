using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WBP.Models
{
   public class Project
    {



        [Key]
        public int ProjectID { get; set; }

        public string? Pro_Title { get; set; }
        public string? Pro_Name { get; set; }
        public string? Methodology { get; set; }
        public decimal? Pro_Budget { get; set; }
        public string? Pro_Status { get; set; }
        public DateTime? Pro_CreatedAt { get; set; }

        // Many to One
        [ForeignKey("Contract")]
        public int ContractID { get; set; }
        public Contract? Contract { get; set; }

        // One to Many
        public List<Milestone> Milestones { get; set; } = new List<Milestone>();
    }
}