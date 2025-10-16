using AutoMapper;
using CQRS_TEMP.APPLICATION.Common.Mappings;
using CQRS_TEMP.DOMAIN.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs
{
    public class BlogVm 
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Author { get; set; }

        public string ImageUrl { get; set; }



    }
}
