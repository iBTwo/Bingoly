using System.ComponentModel.DataAnnotations;

namespace Bingoly.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CurrentStreak { get; set; } = 0;

        [Required]
        public int LongestStreak { get; set; } = 0;

        [Required]
        public int DailyStudyTime { get; set; } = 15;

        [Required]
        public int NonProficientWords { get; set; } = 10;

        [Required]
        public int ProficientWords { get; set; } = 10;

        [Required]
        public bool IsSoundEnabled { get; set; } = true;

        [Required]
        public int VoiceRate { get; set; } = 0;

        [Required]
        public int VoiceVolume { get; set; } = 100;

        [Required]
        public bool AutoCapitalizeEnglish { get; set; } = true;

        [Required]
        public bool AutoCapitalizeVietnamese { get; set; } = true;

        [Required]
        public bool AutoFillPronunciation { get; set; } = true;

        [Required]
        public bool AutoFillWordType { get; set; } = true;

        [Required]
        public bool AutoFillCefrLevel { get; set; } = true;
    }
}
