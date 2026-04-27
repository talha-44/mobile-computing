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
        public string SkillName { get; set; } = string.Empty;

        public SkillStatus Status { get; set; } = SkillStatus.NotStarted;

        // User self-rating from 1 to 5. This controls Learning Hub resource level.
        public int ConfidenceLevel { get; set; } = 1;

        // Used by the dashboard to estimate learning time.
        public int EstimatedHours { get; set; } = 10;

        public DateTime? CompletedDate { get; set; }

        public Color StatusColor => Status switch
        {
            SkillStatus.Completed => Colors.Green,
            SkillStatus.InProgress => Colors.Orange,
            SkillStatus.NotStarted => Colors.Red,
            _ => Colors.Gray
        };

        public string StatusIcon => Status switch
        {
            SkillStatus.Completed => "✔",
            SkillStatus.InProgress => "⏳",
            SkillStatus.NotStarted => "✖",
            _ => "?"
        };

        public string ConfidenceText => ConfidenceLevel switch
        {
            1 => "Very Low",
            2 => "Low",
            3 => "Medium",
            4 => "High",
            5 => "Very High",
            _ => "Unknown"
        };
    }
}