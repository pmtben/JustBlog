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
    public class RateConfiguration : IEntityTypeConfiguration<Rate>
    {
        public void Configure(EntityTypeBuilder<Rate> builder)
        {
            builder.ToTable(nameof(Rate));
            builder.HasKey(x => new { x.PostId, x.UserId });
            builder.HasOne(x => x.Post).WithMany(x => x.Rates).HasForeignKey(x => x.PostId);
            builder.HasOne(x => x.User).WithMany(x => x.Rates).HasForeignKey(x => x.UserId);
        }
    }
}
