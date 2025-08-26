using AutoMapper;
using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Application.Services.Interface;
using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Repository.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Implementtations
{
    public class CommentService : ICommentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CommentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddCommentAsync(CommentCreateDto commentDto)
        {
            var comment = _mapper.Map<Comment>(commentDto);
            comment.Id = Guid.NewGuid();
            comment.CreateDate = DateTime.Now;
            await _unitOfWork.Comments.AddAsync(comment);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task DeleteCommentAsync(Guid id)
        {
            var comment = await _unitOfWork.Comments.GetByIdAsync(id);
            if (comment != null)
            {
                await _unitOfWork.Comments.Delete(comment);
                await _unitOfWork.SaveChangeAsync();
            }
        }

        public IEnumerable<CommentDto> GetAllCommentsInPostAsync(Guid postId)
        {
            var comments = _unitOfWork.Comments.GetCommentsByPostIdAsync(postId).Include(u => u.User);
            var commentDtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
            return commentDtos;
        }

        public IEnumerable<CommentDto> GetCommentAsync()
        {
            var comments = _unitOfWork.Comments.GetAll().Include(u => u.User);
            var commentDtos = _mapper.Map<IEnumerable<CommentDto>>(comments);
            return commentDtos;
        }
    }
}
