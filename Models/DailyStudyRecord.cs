using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bingoly.Models
{
    [Index(nameof(StudyDate))]
    public class DailyStudyRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime StudyDate { get; set; }

        [Required]
        public TimeSpan TotalStudyDuration { get; set; } = TimeSpan.Zero;

        [Required]
        public int CorrectCount { get; set; } = 0;

        [Required]
        public int WrongCount { get; set; } = 0;

        [NotMapped]
        public double AccuracyRate => CorrectCount + WrongCount == 0 ? 0 : (double)CorrectCount / (CorrectCount + WrongCount) * 100;

        [Required]
        public int ProficientWordsCount { get; set; } = 0;

        [Required]
        public int NonProficientWordsCount { get; set; } = 0;

        [Required]
        public int GoalStudyMinutes { get; set; } = 0;

        [Required]
        public int GoalProficientWords { get; set; } = 0;

        [Required]
        public int GoalNonProficientWords { get; set; } = 0;
    }
}
