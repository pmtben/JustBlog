using JustBlog.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Infrastructure.Repository.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category, string>
    {
 
    }
}
