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
    }
}
