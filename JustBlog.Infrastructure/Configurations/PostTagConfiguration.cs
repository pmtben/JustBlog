using JustBlog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Configurations
{
    public class PostTagConfiguration : IEntityTypeConfiguration<PostTag>
    {
        public void Configure(EntityTypeBuilder<PostTag> builder)
        {
            builder.ToTable(nameof(PostTag));
            builder.HasKey(x => new { x.PostId, x.TagName });
            builder.HasOne(x => x.Post).WithMany(x => x.PostTags).HasForeignKey(x => x.PostId);
            builder.HasOne(x => x.Tag).WithMany(x => x.PostTags).HasForeignKey(x => x.TagName);
        }
    }
}
