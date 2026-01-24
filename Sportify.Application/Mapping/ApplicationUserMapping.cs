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
    public class ApplicationUserMapping
    {
        public static ApplicationUser userMapper(RegisterCommand source)
        {
            return new ApplicationUser
            {
                Email = source.Email,
                UserName = source.Username,
                TenantId = source.TenantId,
            };

        }
        public static ApplicationUserDto userDtoMapper(ApplicationUser source)
        {
            return new ApplicationUserDto
            {
                UserId = source.Id,
                Email = source.Email,
                UserName = source.UserName,
                TenantId = source.TenantId,
            };
        }
    }
}
