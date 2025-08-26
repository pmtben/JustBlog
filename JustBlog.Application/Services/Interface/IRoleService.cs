using JustBlog.Application.Dtos.RoleDto;
using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface IRoleService
    {
        Task AddRoleAsync(string roleName);
        Task DeleteRoleAsync(string roleName);
        Task UpdateRoleAsync(string roleName);
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<IEnumerable<User>> GetAllUsersInRoleAsync(string roleName);
        Task AddUserToRoleAsync(string userId, string roleName);
        Task RemoveUserFromRoleAsync(string userId, string roleName);

    }
}
