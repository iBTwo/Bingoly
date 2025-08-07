using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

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

        public ICollection<Vocabulary>? Vocabularies { get; set; }
    }
}
