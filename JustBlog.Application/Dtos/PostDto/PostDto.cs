using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JustBlog.Application.Dtos.PostDto
{
    public class PostDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string PostContent { get; set; }
        public DateTime CreateDate { get; set; }
        public string CategoryName { get; set; }
        public float Rate { get; set; }
        public int Viewer { get; set; }
        public Guid? UserId { get; set; }
        public bool IsPublish { get; set; }
    }
}
