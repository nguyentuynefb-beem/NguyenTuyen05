using System.ComponentModel.DataAnnotations;

namespace NguyenTuyen05.Models
{
    public class Category
    {
        [Required]
        public string? CategoryName { get; set; }

        [Key]
        public int CategoryId { get; set; }
        public List<Product>? Products { get; set; } //Navigation property
    }
}

