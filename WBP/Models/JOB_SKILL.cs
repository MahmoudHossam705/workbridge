using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{
    
        [PrimaryKey(nameof(Job_ID), nameof(SkillID))]
        public class JOB_SKILL
        {
            public int Job_ID { get; set; }
            public int SkillID { get; set; }

            [ForeignKey("Job_ID")]
            public Job? Job { get; set; }

            [ForeignKey("SkillID")]
            public Skill? Skill { get; set; }
        }
    }

