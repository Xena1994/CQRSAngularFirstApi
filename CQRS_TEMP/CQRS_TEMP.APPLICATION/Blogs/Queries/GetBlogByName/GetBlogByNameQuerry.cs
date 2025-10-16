using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByName
{
    public class GetBlogByNameQuerry : IRequest<List<BlogVm>>
    {
        public string blogName { get; set; }
    }
}
