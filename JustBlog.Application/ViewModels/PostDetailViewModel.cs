using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Dtos.PostDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.ViewModel
{
    public class PostDetailViewModel
    {
        public PostDetailDto Post { get; set; } = new();
        public List<CommentDto> Comments { get; set; } = new();
    }
}
