using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.RoleDto
{
    public class RoleDto
    {
        public string RoleName { get; set; }
        public List<User> Users { get; set; }
    }
}
