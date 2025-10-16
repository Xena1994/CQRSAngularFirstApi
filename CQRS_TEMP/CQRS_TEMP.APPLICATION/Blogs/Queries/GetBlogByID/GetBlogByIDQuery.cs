using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByID
{
    public class GetBlogByIDQuery : IRequest <BlogVm>
    {
        public int blog_ID { get; set; }
    }
}
