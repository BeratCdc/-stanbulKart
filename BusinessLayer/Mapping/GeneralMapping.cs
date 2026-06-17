using AutoMapper;
using BusinessLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<User, UserListDto>().ReverseMap();
            CreateMap<User, UserAddDto>().ReverseMap();
            CreateMap<User, UserRegisterDto>().ReverseMap();
            CreateMap<User, UserLoginDto>().ReverseMap();
            CreateMap<User, UserUpdateDto>().ReverseMap();


            CreateMap<Card, CardListDto>().ReverseMap();
            CreateMap<Card, CardAddDto>().ReverseMap();
            CreateMap<Card, CardUpdateDto>().ReverseMap();
            
        }
    }
}
