using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{

    [PrimaryKey(nameof(FreelancerID), nameof(SkillID))]
    public class Freelancer_Skill
    {
        public int FreelancerID { get; set; }
        public int SkillID { get; set; }

        // Many to One
        [ForeignKey("FreelancerID")]
        public Freelancer? Freelancer { get; set; }

        // Many to One
        [ForeignKey("SkillID")]
        public Skill? Skill { get; set; }
    }
}