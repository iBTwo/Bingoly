using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bingoly.Models
{
    [Index(nameof(CategoryName), IsUnique = true)]
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string CategoryName { get; set; }
        [NotMapped]
        public int TotalVocabulary { get; set; }

        public ICollection<Vocabulary>? Vocabularies { get; set; }
    }
}
