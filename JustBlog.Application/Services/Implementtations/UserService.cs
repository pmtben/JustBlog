using AutoMapper;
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
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user != null)
            {
                await _unitOfWork.Users.Delete(user);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return userDtos;
        }

        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            var userDto = _mapper.Map<UserDto>(user);
            return userDto;
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            return await _unitOfWork.Users.GetByCondition(username, password);
        }

        public Task RegisterAsync(UserCreateDto registerDto)
        {
           var user = _mapper.Map<User>(registerDto);
            user.Id = Guid.NewGuid();
            user.CreateDate = DateTime.Now;
            user.Rolename = "Contributor";
            user.Avatar = "default-avatar.png";
            _unitOfWork.Users.AddAsync(user);
            return _unitOfWork.SaveChangeAsync();
        }
    }
}
