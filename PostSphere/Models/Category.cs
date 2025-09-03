using System.ComponentModel.DataAnnotations;

namespace PostSphere.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "The Name is Required")]
        [MaxLength(100, ErrorMessage = "The Name cannot exceed 100 characters")]
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Post>? Posts { get; set; }
    }
}
