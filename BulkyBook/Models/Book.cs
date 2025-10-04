using System.ComponentModel.DataAnnotations;

namespace BulkyBook.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }
        [Required]
        [MaxLength(50)]
        public required string Author { get; set; }

        [Required]
        [Range(0,1000)]
        public decimal Price { get; set; }
    }
}
