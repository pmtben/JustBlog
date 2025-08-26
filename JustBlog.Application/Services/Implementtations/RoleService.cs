using AutoMapper;
using JustBlog.Application.Dtos.RoleDto;
using JustBlog.Application.Dtos.UserDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Implementtations
{

    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public Task AddRoleAsync(string roleName)
        {
            throw new NotImplementedException();
        }

        public Task AddUserToRoleAsync(string userId, string roleName)
        {
            throw new NotImplementedException();
        }

        public Task DeleteRoleAsync(string roleName)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            var rolesDto = _mapper.Map<IEnumerable<RoleDto>>(roles);
            return rolesDto;
        }

        public Task<IEnumerable<User>> GetAllUsersInRoleAsync(string roleName)
        {
            throw new NotImplementedException();
        }

        public Task RemoveUserFromRoleAsync(string userId, string roleName)
        {
            throw new NotImplementedException();
        }

        public Task UpdateRoleAsync(string roleName)
        {
            throw new NotImplementedException();
        }
    }
}
