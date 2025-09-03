using Microsoft.AspNetCore.Mvc.Rendering;

namespace PostSphere.Models.ViewModels
{
    public class PostViewModel
    {
        public Post Post { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; }
        public IFormFile? FeaturedImage { get; set; }
    }
}
