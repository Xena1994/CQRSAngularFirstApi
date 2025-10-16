using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_TEMP.DOMAIN.Repository;
using AutoMapper;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs
{
    public class GetBlogQuerryHandler : IRequestHandler<GetBlogQuerry, List<BlogVm>>
    {

        private readonly IBlogRepository rep;

        private readonly IMapper map;
        public GetBlogQuerryHandler(IBlogRepository blogRepository, IMapper mappper)
        {
            rep = blogRepository;
            map = mappper;
        }

        public async Task<List<BlogVm>> Handle(GetBlogQuerry request, CancellationToken cancellationToken)
        {
            var blogs = await rep.GetAllBlogsAsync();

            return  map.Map<List<BlogVm>>(blogs);
        }
    }
}
