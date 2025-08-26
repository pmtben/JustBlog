using AutoMapper;
using JustBlog.Application.Dtos.CategoryDto;
using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Dtos.PostDto;
using JustBlog.Application.Dtos.RateDto;
using JustBlog.Application.Dtos.RoleDto;
using JustBlog.Application.Dtos.TagDto;
using JustBlog.Application.Dtos.UserDto;
using JustBlog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace JustBlog.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //Category
            CreateMap<Category,CategoryDto>().ReverseMap();
            CreateMap<Category, CategoryCreateDto>().ReverseMap();
            CreateMap<Category, CategoryDetailDto>().ReverseMap();

            //Comment
            CreateMap<Comment, CommentDto>().ForMember(cd => cd.DisplayName, c => c.MapFrom(s => s.User.DisplayName));
            CreateMap<Comment, CommentCreateDto>().ReverseMap();

            //Post
            CreateMap<Post, PostDto>().ReverseMap();
            CreateMap<Post, PostCreateDto>().ReverseMap();
            CreateMap<Post, PostDetailDto>().ReverseMap();
            CreateMap<Post, PostUpdateDto>().ForMember(pu => pu.Tags, p => p.MapFrom(o => o.PostTags.Select(pt => pt.TagName).ToList()));


            //PostTag

            //Rate
            CreateMap<Rate, RateDto>().ReverseMap();

            //Role
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Role, RoleCreateDto>().ReverseMap();

            //Tag
            CreateMap<Tag, TagDto>().ReverseMap();
            CreateMap<Tag, TagCreateDto>().ReverseMap();
            CreateMap<Tag, TagMostDto>().ReverseMap();

            //User
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserCreateDto>().ReverseMap();
        }
    }
}
