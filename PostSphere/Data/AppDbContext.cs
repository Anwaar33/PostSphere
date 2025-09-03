using Microsoft.EntityFrameworkCore;
using PostSphere.Models;

namespace PostSphere.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData
            (
                
                new Category { Id = 1, Name = "Technology" },
                new Category { Id = 2, Name = "Health"},
                new Category { Id = 3, Name = "LifeStyle"}
                 
            );

            modelBuilder.Entity<Post>().HasData
            (
                new Post 
                { 
                    Id = 1, 
                    Title = "The Rise of AI: Transforming the Future", 
                    Content = "Artificial Intelligence (AI) is rapidly changing the world around us. From self-driving cars to advanced data analytics, AI is revolutionizing industries and creating new opportunities. In this article, we explore the impact of AI on various sectors and what the future holds.", 
                    Author = "John Doe", 
                    FeaturedImagePath = "/images/ai-future.jpg", 
                    PublishedDate = new DateTime(2025,1,1), 
                    CategoryId = 1 
                },
                new Post 
                { 
                    Id = 2, 
                    Title = "10 Tips for a Healthier Lifestyle", 
                    Content = "Living a healthy lifestyle doesn't have to be complicated. Here are 10 simple tips to help you improve your overall well-being, from eating nutritious foods to staying active and managing stress.", 
                    Author = "Jane Smith", 
                    FeaturedImagePath = "/images/healthy-lifestyle.jpg", 
                    PublishedDate = new DateTime(2025, 3, 1), 
                    CategoryId = 2 
                },
                new Post 
                { 
                    Id = 3, 
                    Title = "Exploring the Great Outdoors: Top Hiking Trails", 
                    Content = "Hiking is a fantastic way to connect with nature and stay fit. In this article, we highlight some of the best hiking trails around the world that offer breathtaking views and unforgettable experiences.", 
                    Author = "Emily Johnson", 
                    FeaturedImagePath = "/images/hiking-trails.jpg", 
                    PublishedDate = new DateTime(2025, 7, 1), 
                    CategoryId = 3 
                }
            );

            
        }



    }
}
