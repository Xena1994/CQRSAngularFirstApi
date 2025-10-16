using AutoMapper;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Entity;
using CQRS_TEMP.DOMAIN.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Commands.CreateBlog
{
    public class CreateBlogHandler : IRequestHandler<CreateBlogCommand, BlogVm>
    {
        private readonly IBlogRepository rep;
        private readonly IMapper map;

        public CreateBlogHandler(IBlogRepository blogRepository, IMapper mapper)
        {
            rep = blogRepository;
            map = mapper;
        }

        public async Task<BlogVm> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {

            var bl = map.Map<Blog>(request);

            var result = await rep.CreateAsync(bl);

            var vm = map.Map<BlogVm>(result);

            return vm;
        }

    }
}
