using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WBP.Models;

namespace WBP.Models
{
    
    [PrimaryKey(nameof(FreelancerID), nameof(Phone))]
    public class Freelancer_Phone
    {
        public int FreelancerID { get; set; }
        public string Phone { get; set; } = null!;

        [ForeignKey("FreelancerID")]
        public Freelancer? Freelancer { get; set; }
    }
}
