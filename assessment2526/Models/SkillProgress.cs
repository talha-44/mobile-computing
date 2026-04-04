using Microsoft.Maui.Graphics;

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

        // NEW: Estimated time to learn this skill
        public int EstimatedHours { get; set; } = 10;

        // NEW: Track completion date
        public DateTime? CompletedDate { get; set; }

        // NEW: UI Color
        public Color StatusColor => Status switch
        {
            SkillStatus.Completed => Colors.Green,
            SkillStatus.InProgress => Colors.Orange,
            SkillStatus.NotStarted => Colors.Red,
            _ => Colors.Gray
        };

        // NEW: UI Icon
        public string StatusIcon => Status switch
        {
            SkillStatus.Completed => "✔",
            SkillStatus.InProgress => "⏳",
            SkillStatus.NotStarted => "✖",
            _ => "?"
        };
    }
}