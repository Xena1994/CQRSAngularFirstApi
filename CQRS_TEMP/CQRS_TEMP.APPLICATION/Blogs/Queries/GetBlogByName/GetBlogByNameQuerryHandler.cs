using AutoMapper;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByName
{
    public class GetBlogByNameQuerryHandler : IRequestHandler<GetBlogByNameQuerry, List<BlogVm>>
    {
        private readonly IBlogRepository rep;

        private readonly IMapper map;
        public GetBlogByNameQuerryHandler(IBlogRepository blogRepository, IMapper mappper)
        {
            rep = blogRepository;
            map = mappper;
        }


        public async Task<List<BlogVm>> Handle(GetBlogByNameQuerry request, CancellationToken cancellationToken)
        {
            var blogs = await rep.GetByNameAsync(request.blogName);

            return map.Map<List<BlogVm>>(blogs);
        }
    }
}
