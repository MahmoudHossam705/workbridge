using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WBP.Models;

namespace WBP.Models
{
        public class Job
        {
            [Key]
            public int Job_ID { get; set; }

            public string JobTitle { get; set; } = null!;   
            public decimal? JobBudget { get; set; }         
            public DateTime? JobDeadline { get; set; }    
            public DateTime? PostedDate { get; set; }      
            public string? JobType { get; set; }           

            //   Many-to-One 
            [ForeignKey("Client")]
            public int ClientID { get; set; }                
            public Client? Client { get; set; }

            // ===== One-to-Many 
            public List<Proposal> Proposals { get; set; } = new();

             // ===== Many-to-Many  
             public List<JOB_SKILL> JOB_SKILLs { get; set; } = new();
        }
    
}
