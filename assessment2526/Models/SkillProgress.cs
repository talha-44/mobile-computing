using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerCoach.Models
{
    public enum SkillStatus
    {
        NotStarted,
        InProgress,
        Completed
    }

    public class SkillProgress
    {
        public string SkillName { get; set; }
        public SkillStatus Status { get; set; }
    }
}