using CQRS_TEMP.DOMAIN.Entity;
using CQRS_TEMP.DOMAIN.Repository;
using CQRS_TEMP.INFRASTRUCTURE.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.INFRASTRUCTURE.Repository
{
    public class BlogRepository : IBlogRepository
    {

        private readonly BlogDbContext db;

        public BlogRepository(BlogDbContext database)
        {
            db = database;
        }

        public async Task<Blog> CreateAsync(Blog blog)
        {
            await db.Blogs.AddAsync(blog);
            await db.SaveChangesAsync();
            return blog;
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await db.Blogs.Where(model => model.Id == id).ExecuteDeleteAsync();
        }

        public async Task<List<Blog>> GetAllBlogsAsync()
        {
            return await db.Blogs.ToListAsync();
        }

        public async Task<Blog> GetByIdAsync(int id)
        {
            return await db.Blogs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Blog>> GetByNameAsync(string name)
        {
            return await db.Blogs.AsNoTracking().Where(b => b.Name.Contains(name)).ToListAsync();
        }

        public async Task<int> UpdateAsync(int id, Blog blog)
        {
            return await db.Blogs.Where(model => model.Id == id).ExecuteUpdateAsync(setters =>
            setters.SetProperty(m => m.Name, blog.Name)
            .SetProperty(m => m.Description, blog.Description)
            .SetProperty(m => m.Author, blog.Author)
            .SetProperty(m => m.ImageUrl, blog.ImageUrl));
        }
    }
}
