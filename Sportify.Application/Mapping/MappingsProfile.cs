using AutoMapper;
using Microsoft.Extensions.Hosting.Internal;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.Features.ApplicationUser.Models;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Mapping
{
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            CreateMap<ApplicationUser, ApplicationUserDto>()
                .ForMember(dest=>dest.UserId, opt=>opt.MapFrom(src=>src.Id)).ReverseMap();

            CreateMap<RegisterCommand, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.TenantId, opt => opt.MapFrom(src => src.TenantId))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore());


        }
    }
}
