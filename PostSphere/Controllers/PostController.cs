using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PostSphere.Data;
using PostSphere.Models.ViewModels;


namespace PostSphere.Controllers
{
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly string[] _allowedExtension = { ".jpg", ".jpeg", ".png", ".gif" };
        public PostController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            var postViewModel = new PostViewModel();
            postViewModel.Categories = _context.Categories
                .Select( x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name

                }).ToList();

            return View(postViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(PostViewModel postViewModel)
        {
            if(ModelState.IsValid)
            {
                var inputFileExtension = Path.GetExtension(postViewModel.FeaturedImage.FileName).ToLower();
                bool isAllowed = _allowedExtension.Contains(inputFileExtension);

                if(!isAllowed)
                {
                    ModelState.AddModelError("FeaturedImage", "Only .jpg, .jpeg, .png, .gif files are allowed.");
                    return View(postViewModel);
                }

               postViewModel.Post.FeaturedImagePath = await UplodeFiletoFolder(postViewModel.FeaturedImage);
               await _context.Posts.AddAsync(postViewModel.Post);
               await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(postViewModel);
        }

        private async Task<string> UplodeFiletoFolder(IFormFile file)
        {
            var inputFileExtension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + inputFileExtension;
            var wwwRootPath = _webHostEnvironment.WebRootPath;
            var imagesFolderPath = Path.Combine(wwwRootPath, "images");

            if (!Directory.Exists(imagesFolderPath))
            {
                Directory.CreateDirectory(imagesFolderPath);
            }

            var filePath = Path.Combine(imagesFolderPath, fileName);
            try
            {
                await using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

            }
            catch (Exception ex) 
            {
                return "Error Uploading Image: " + ex.Message;
            }

            return "images/" + fileName;
        }
    }
}
