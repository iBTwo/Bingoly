using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bingoly.Models
{
    [Index(nameof(EnglishWord), IsUnique = true)]
    public class Vocabulary
    {
        [Key]
        public int VocabularyId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string EnglishWord { get; set; }

        [Required]
        [MaxLength(100)]
        public required string VietnameseWord { get; set; }

        [MaxLength(100)]
        public string? Pronunciation { get; set; }

        [MaxLength(15)]
        public string? WordType { get; set; }

        [MaxLength(2)]
        public string? CefrLevel { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsFavorite { get; set; } = false;

        [Required]
        public int CorrectCount { get; set; } = 0;
        [Required]
        public int WrongCount { get; set; } = 0;

        [NotMapped]
        public int TotalStudyCount => CorrectCount + WrongCount;

        [Required]
        public double Proficient { get; set; } = 0;

        public int CorrectTracking { get; set; } = 0;

        [Required]
        public DateTime LastStudiedDate { get; set; } = DateTime.Now;

        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}