using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.PostDto
{
    public class PostCreateDto
    {
        public string Title { get; set; }
        public string PostContent { get; set; }
        public string CategoryName { get; set; }
        public Guid UserId { get; set; }
        public List<String> TagNames { get; set; }
    }
}
