using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PostSphere.Data;
using PostSphere.Models.ViewModels;

namespace PostSphere.Controllers
{
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        public PostController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Create()
        {
            var postViewModel = new PostViewModel();
            postViewModel.Categories = _context.Categories
                .Select( x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name

                }).ToList();

            return View();
        }
    }
}
