using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Dtos.UserDto;
using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface IUserService
    {
        Task DeleteUserAsync(Guid id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<User> LoginAsync(string username, string password);
        Task RegisterAsync(UserCreateDto registerDto);
    }
}
