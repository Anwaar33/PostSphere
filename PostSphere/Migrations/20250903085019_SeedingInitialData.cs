using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PostSphere.Migrations
{
    /// <inheritdoc />
    public partial class SeedingInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, null, "Technology" },
                    { 2, null, "Health" },
                    { 3, null, "LifeStyle" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Author", "CategoryId", "Content", "FeaturedImagePath", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, "John Doe", 1, "Artificial Intelligence (AI) is rapidly changing the world around us. From self-driving cars to advanced data analytics, AI is revolutionizing industries and creating new opportunities. In this article, we explore the impact of AI on various sectors and what the future holds.", "/images/ai-future.jpg", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Rise of AI: Transforming the Future" },
                    { 2, "Jane Smith", 2, "Living a healthy lifestyle doesn't have to be complicated. Here are 10 simple tips to help you improve your overall well-being, from eating nutritious foods to staying active and managing stress.", "/images/healthy-lifestyle.jpg", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "10 Tips for a Healthier Lifestyle" },
                    { 3, "Emily Johnson", 3, "Hiking is a fantastic way to connect with nature and stay fit. In this article, we highlight some of the best hiking trails around the world that offer breathtaking views and unforgettable experiences.", "/images/hiking-trails.jpg", new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Exploring the Great Outdoors: Top Hiking Trails" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
