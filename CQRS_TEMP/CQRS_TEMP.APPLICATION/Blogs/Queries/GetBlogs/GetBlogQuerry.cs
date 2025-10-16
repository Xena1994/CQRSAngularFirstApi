using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs
{
    public class GetBlogQuerry : IRequest<List<BlogVm>>
    {
    }
}
