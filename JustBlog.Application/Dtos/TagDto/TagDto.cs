using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.TagDto
{
    public class TagDto
    {
        public string NameTag { get; set; }
        public List<PostTag> PostTags { get; set; } = new();
    }
}
