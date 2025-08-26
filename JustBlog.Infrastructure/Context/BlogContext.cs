using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Context
{
    public class BlogContext : DbContext
    {
        public BlogContext(DbContextOptions options) : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostTag> PostTags { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Rate> Rates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new PostConfiguration());
            modelBuilder.ApplyConfiguration(new PostTagConfiguration());
            modelBuilder.ApplyConfiguration(new TagConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new RateConfiguration());

            // seed data

            //roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleName = "Contributor" },
                new Role { RoleName = "Blog Owner" }
            );

            //users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = new Guid("7c0f7be6-aa56-4c08-baeb-3bc3e6055cef"),
                    UserName = "admin",
                    Password = "admin",
                    DisplayName = "Admin",
                    Email = "admin@gmail.com",
                    DateOfBirth = new DateOnly(1999, 1, 1),
                    Avatar = "default-avatar.png",
                    Rolename = "Blog Owner"
                },
                new User
                {
                    Id = new Guid("eac6fcee-ee63-4aaf-90d3-5a03ba85690f"),
                    UserName = "toanpm",
                    Password = "toan123",
                    DisplayName = "Toan",
                    Email = "toan@gmail.com",
                    DateOfBirth = new DateOnly(2003, 10, 19),
                    Avatar = "toan-avatar.png",
                    Rolename = "Contributor"
                },

                new User
                {
                    Id = new Guid("3854f0b4-188f-4300-91f3-4994c0465355"),
                    UserName = "phunx",
                    Password = "phu123",
                    DisplayName = "Phu",
                    Email = "phu@gmail.com",
                    DateOfBirth = new DateOnly(2003, 10, 20),
                    Avatar = "phu-avatar.png",
                    Rolename = "Contributor"
                },

                new User
                {
                    Id = new Guid("15b04d8b-9435-4cbc-8893-36805909a965"),
                    UserName = "datnt",
                    Password = "dat123",
                    DisplayName = "Dat",
                    Email = "dat@gmail.com",
                    DateOfBirth = new DateOnly(2003, 9, 20),
                    Avatar = "dat-avatar.png",
                    Rolename = "Contributor"
                }
            );

            //categories
            modelBuilder.Entity<Category>().HasData(
                new Category { NameCategory = "Technology" },
                new Category { NameCategory = "Family" },
                new Category { NameCategory = "Job" }
            );

            //tags
            modelBuilder.Entity<Tag>().HasData(
                new Tag { NameTag = "C#" },
                new Tag { NameTag = "ASP.NET" },
                new Tag { NameTag = "SQL Server" },
                new Tag { NameTag = "Entity Framework" },
                new Tag { NameTag = "JavaScript" },
                new Tag { NameTag = "React" },
                new Tag { NameTag = "Angular" },
                new Tag { NameTag = "Vue" }
            );

            //posts
            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = new Guid("732182da-1485-4f1c-8411-2b25532c8026"),
                    Title = "Introduction to C#",
                    PostContent = "This is the content of Introduction to C#," + 
                    "This is the content of Introduction to C#This is the content of Introduction to C#" + 
                    "This is the content of Introduction to C#This is the content of Introduction to C#" + 
                    "This is the content of Introduction to C#",
                    CategoryName = "Technology",
                    IsPublish = true,
                    UserId = new Guid("eac6fcee-ee63-4aaf-90d3-5a03ba85690f")
                },
                new Post
                {
                    Id = new Guid("9499bc8c-bbfd-4d83-87ee-71b339b6d043"),
                    Title = "Introduction to ASP.NET",
                    PostContent = "This is the content of Introduction to ASP.NET," +
                    "This is the content of Introduction to ASP.NET" +
                    "This is the content of Introduction to ASP.NET" +
                    "This is the content of Introduction to ASP.NET" +
                    "This is the content of Introduction to ASP.NET",
                    CategoryName = "Technology",
                    IsPublish = true,
                    UserId = new Guid("3854f0b4-188f-4300-91f3-4994c0465355")
                },

                new Post
                {
                    Id = new Guid("39650BA8-33E1-43ED-8CDB-B491DD98AF7C"),
                    Title = "Abc",
                    PostContent = "Mình ít khi về quê, một hai năm gần đây mình chỉ về quê vào một số ngày lễ lớn. " +
                    "Đợt này mình về dài dài là để làm mấy cái răng đã hành hạ mình suốt thời gian qua. " +
                    "Và lần về quê này khiến mình đưa ra quyết định là mình sẽ về quê vào mỗi mùa hoa vải nở, tức là giữa tháng 3 dương lịch ",
                    CategoryName = "Family",
                    IsPublish = true,
                    UserId = new Guid("EAC6FCEE-EE63-4AAF-90D3-5A03BA85690F")
                }
            );

            //posttags
            modelBuilder.Entity<PostTag>().HasData(
                new PostTag { PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"), TagName = "C#" },
                new PostTag { PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"), TagName = "ASP.NET" }
            );

            //comments
            modelBuilder.Entity<Comment>().HasData(
                new Comment
                {
                    Id = new Guid("5812b215-1848-4de3-9802-624af8644b85"),
                    PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"),
                    CommentContent = "This is the first comment",
                    UserId = new Guid("3854f0b4-188f-4300-91f3-4994c0465355")
                },
                new Comment
                {
                    Id = new Guid("4c6a3db8-661c-414f-86c6-2e99b2132ecd"),
                    PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"),
                    CommentContent = "This is the second comment",
                    UserId = new Guid("eac6fcee-ee63-4aaf-90d3-5a03ba85690f")
                }
            );

            //rates
            modelBuilder.Entity<Rate>().HasData(
                new Rate
                {
                    PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"),
                    Score = 5,
                    UserId = new Guid("3854f0b4-188f-4300-91f3-4994c0465355")
                },
                new Rate
                {
                    PostId = new Guid("732182da-1485-4f1c-8411-2b25532c8026"),
                    Score = 4,
                    UserId = new Guid("15b04d8b-9435-4cbc-8893-36805909a965")
                }
            );
        }
    }
}
