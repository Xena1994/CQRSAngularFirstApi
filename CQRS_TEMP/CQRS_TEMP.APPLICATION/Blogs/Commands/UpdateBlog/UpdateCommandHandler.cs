using AutoMapper;
using CQRS_TEMP.APPLICATION.Blogs.Commands.CreateBlog;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Entity;
using CQRS_TEMP.DOMAIN.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Commands.UpdateBlog
{
    public class UpdateCommandHandler : IRequestHandler<UpdateBlogCommand, int>
    {
        private readonly IBlogRepository rep;
        private readonly IMapper map;

        public UpdateCommandHandler(IBlogRepository blogRepository, IMapper mapper)
        {
            rep = blogRepository;
            map = mapper;
        }
        public async Task<int> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            var updateByEntity = map.Map<Blog>(request);

            return await rep.UpdateAsync(request.Id, updateByEntity);

        }
    }
}
