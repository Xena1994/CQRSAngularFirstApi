using CQRS_TEMP.DOMAIN.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Commands.DeleteBlog
{
    public class DeleteBlogHandler : IRequestHandler<DeleteBlogCommand, int>
    {
        private readonly IBlogRepository bl;
        public DeleteBlogHandler(IBlogRepository blog)
        {
            bl = blog;
        }
        public async Task<int> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            return await bl.DeleteAsync(request.Id);
        }
    }
}
