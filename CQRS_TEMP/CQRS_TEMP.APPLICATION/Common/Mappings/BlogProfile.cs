using AutoMapper;
using CQRS_TEMP.APPLICATION.Blogs.Commands.CreateBlog;
using CQRS_TEMP.APPLICATION.Blogs.Commands.UpdateBlog;
using CQRS_TEMP.APPLICATION.Blogs.Queries.GetBlogs;
using CQRS_TEMP.DOMAIN.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_TEMP.APPLICATION.Common.Mappings
{

    public class BlogProfile : Profile
    {
          public BlogProfile()
          {
                CreateMap<CreateBlogCommand, Blog>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore()) // Ignoruj Id, jeśli jest ustawiane przez bazę danych
                    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                    .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                    .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
                    .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl));

                CreateMap<Blog, BlogVm>();

                CreateMap<UpdateBlogCommand, Blog>()
                   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id)) 
                   .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                   .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                   .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
                   .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl));
          }
    }
}
