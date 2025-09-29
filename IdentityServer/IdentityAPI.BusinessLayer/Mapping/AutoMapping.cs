using AutoMapper;
using IdentityAPI.CoreLayer.DTOs;
using IdentityAPI.CoreLayer.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityAPI.BusinessLayer.Mapping
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<ProductDto,Product>().ReverseMap();
            CreateMap<AppUser,AppUserDto>().ReverseMap();
        }
    }
}
