using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class Category : BaseEntity
    {
        public string NameCategory { get; set; }

        public List<Post> Posts { get; set; }
    }
}
