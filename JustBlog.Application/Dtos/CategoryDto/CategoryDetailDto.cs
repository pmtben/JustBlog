using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.CategoryDto
{
    public class CategoryDetailDto
    {
        public List<Post> Posts { get; set; }
    }
}
