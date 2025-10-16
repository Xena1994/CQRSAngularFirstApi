using AutoMapper;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByID
{
    public class GetBlogByIDQueryHandler : IRequestHandler<GetBlogByIDQuery, BlogVm>
    {
        private readonly IBlogRepository rep;
        private readonly IMapper map;

        public GetBlogByIDQueryHandler(IBlogRepository blogRepository, IMapper mapper)
        {
            rep = blogRepository;
            map = mapper;
        }

        public async Task<BlogVm> Handle(GetBlogByIDQuery request, CancellationToken cancellationToken)
        {
            var b = await rep.GetByIdAsync(request.blog_ID);
            return map.Map<BlogVm>(b);
        }
    }
}
