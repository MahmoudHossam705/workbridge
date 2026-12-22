using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WBP.Models
{
      public class Milestone
    {


        [Key]
        public int MilestoneNo { get; set; }

        public string? Miles_Name { get; set; }
        public string? Miles_Status { get; set; }
        public DateTime? Miles_DueDate { get; set; }
        public int? SequenceNum { get; set; }

        // Many to One
        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        public Project? Project { get; set; }
    }
}
