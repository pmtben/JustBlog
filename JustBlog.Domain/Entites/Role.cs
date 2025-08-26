using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Domain.Entites
{
    public class Role : BaseEntity
    {
        public string RoleName { get; set; }

        public List<User> Users { get; set; }
    }
}
