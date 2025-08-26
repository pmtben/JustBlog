using JustBlog.Domain.Entites;
using JustBlog.Infrastructure.Context;
using JustBlog.Infrastructure.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Implementations
{
    public class TagRepository : GenericRepository<Tag, string>, ITagRepository
    {
        public TagRepository(BlogContext context) : base(context)
        {
        }

        public async Task<List<Tag>> GetMostTags()
        {
            return await _context.PostTags
                .GroupBy(pt => pt.TagName)  // Nhóm theo TagId
                .OrderByDescending(g => g.Count()) // Sắp xếp giảm dần theo số lần xuất hiện
                .Take(10) // Lấy 10 tag phổ biến nhất
                .Select(g => new Tag
                {
                    NameTag = g.Key,
                    
                })
                .ToListAsync();
        }

        public async Task<List<Tag>> GetTagsInPostAsync(Guid id)
        {
            return await _context.PostTags
                .Where(pt => pt.PostId == id)
                .Select(pt => pt.Tag)
                .ToListAsync();
        }
    }
}
