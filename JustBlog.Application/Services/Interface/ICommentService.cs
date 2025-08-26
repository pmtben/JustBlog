using JustBlog.Application.Dtos.CommentDto;
using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Services.Interface
{
    public interface ICommentService
    {
        IEnumerable<CommentDto> GetAllCommentsInPostAsync(Guid postId);
        Task AddCommentAsync(CommentCreateDto commentDto);
        Task DeleteCommentAsync(Guid id);
        IEnumerable<CommentDto> GetCommentAsync();
    }
}
