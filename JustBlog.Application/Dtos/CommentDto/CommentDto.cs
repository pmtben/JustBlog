using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.CommentDto
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public string CommentContent { get; set; }
        public DateTime CreateDate { get; set; }

        public string DisplayName { get; set; }
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
    }
}
