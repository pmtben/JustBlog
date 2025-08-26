using JustBlog.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.RateDto
{
    public class RateDto
    {
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        public float Score { get; set; }
    }
}
