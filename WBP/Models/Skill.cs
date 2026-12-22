using System.ComponentModel.DataAnnotations;
using WBP.Models;

namespace WBP.Models
{
 
    public class Skill
    {

        [Key]
        public int SkillID { get; set; }

        public string NameSkill { get; set; } = null!;
        public string? Category { get; set; }
        public string? Proficiency_level { get; set; }

        // Many to Many (through Freelancer_Skill)
         List<Freelancer_Skill> Freelancer_Skills { get; set; } = new List<Freelancer_Skill>();

        // Many to Many (through Job_Skill)
        public List<JOB_SKILL> JOB_SKILLs { get; set; } = new List<JOB_SKILL>();
    }
}