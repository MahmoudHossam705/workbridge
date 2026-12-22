using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{
    public class Proposal
    {



        [Key]
        public int ProposalID { get; set; }

        public string? Cover_Letter { get; set; }
        public decimal? Bid_Amount { get; set; }
        public string? Proposal_Status { get; set; }
        public DateTime? Submission_Date { get; set; }

        // Many to One
        [ForeignKey("Job")]
        public int Job_ID { get; set; }
        public Job? Job { get; set; }

        // One to Many
        public List<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
