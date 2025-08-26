using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class Comment : BaseEntity
    {
        public Guid Id { get; set; }
        public string CommentContent { get; set; }

        public Guid? PostId { get; set; }
        public Post Post { get; set; }

        public Guid? UserId { get; set; }
        public User User { get; set; }
    }
}
