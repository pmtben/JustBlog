using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class User : BaseEntity
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Avatar { get; set; }

        public List<Post> Posts { get; set; }
        public List<Comment> Comments { get; set; }

        public string Rolename { get; set; }
        public Role Role { get; set; }
        public List<Rate> Rates { get; set; } = new();
    }
}
