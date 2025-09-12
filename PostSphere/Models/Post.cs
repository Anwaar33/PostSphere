using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PostSphere.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="The Title is Required")]
        [MaxLength(400, ErrorMessage ="The Title cannot exceed 400 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "The Content is Required")]
        public string Content { get; set; }
        [Required(ErrorMessage = "The Auther is Required")]
        [MaxLength(100, ErrorMessage = "The Content cannot exceed 100 characters")]
        public string Author { get; set; }

        [ValidateNever]
        public string FeaturedImagePath { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; } = DateTime.Now;
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category? Category { get; set; }

        public ICollection<Comment>? Comments { get; set; }
    }
}
