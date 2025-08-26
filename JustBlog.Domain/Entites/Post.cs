using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class Post : BaseEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string PostContent { get; set; }
        public string CategoryName { get; set; }
        public Category Category { get; set; }
        public int Viewer { get; set; }
        public bool IsPublish { get; set; }

        public List<Comment> Comments { get; set; }

        public Guid? UserId { get; set; }
        public User User { get; set; }

        public List<PostTag> PostTags { get; set; } = new();

        public List<Rate> Rates { get; set; } = new();
    }
}
