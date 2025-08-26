using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class Tag : BaseEntity
    {
        public string NameTag { get; set; }
        public List<PostTag> PostTags { get; set; } = new();
    }
}
