using CQRS_TEMP.APPLICATION.Blogs.Commands.CreateBlog;
using CQRS_TEMP.APPLICATION.Blogs.Commands.DeleteBlog;
using CQRS_TEMP.APPLICATION.Blogs.Commands.UpdateBlog;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByID;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogByName;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CQRS_TEMP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ApiBaseController
    {
        // GET: api/Blog/all
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAsync()
        {
            var blogs = await Mediator.Send(new GetBlogQuerry());
            return Ok(blogs);
        }

        // GET: api/Blog/byID?id=123
        [HttpGet("byID")]
        public async Task<IActionResult> GetByIdAsync([FromQuery] int id)
        {
            var blog = await Mediator.Send(new GetBlogByIDQuery() { blog_ID = id });
            if (blog == null) return NotFound();
            return Ok(blog);
        }

        // GET: api/Blog/byName?BlogName=SomeName
        [HttpGet("byName")]
        public async Task<IActionResult> GetByNameAsync([FromQuery] string BlogName)
        {
            var blogs = await Mediator.Send(new GetBlogByNameQuerry() { blogName = BlogName });

            if (blogs.Count == 0) return Ok("Lista jest pusta");
            return Ok(blogs);
        }

        // POST: api/Blog/addNew
        [HttpPost("addNew")]
        public async Task<IActionResult> CreateBlog([FromBody] CreateBlogCommand command)
        {
            BlogVm created = await Mediator.Send(command);
            return Ok(created.Id);
        }

        // POST: api/Blog/Update?id=123
        [HttpPost("Update")]
        public async Task<IActionResult> UpdateBlog([FromQuery] int id, [FromBody] UpdateBlogCommand command)
        {
            if (id != command.Id) return BadRequest();
            await Mediator.Send(command);
            return Ok(id);
        }

        // DELETE: api/Blog/Delete?id=123
        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteBlog([FromQuery] int id)
        {
            int p = await Mediator.Send(new DeleteBlogCommand { Id = id });
            if (p == 0) return BadRequest();

            return Ok(p);
        }
    }
}
