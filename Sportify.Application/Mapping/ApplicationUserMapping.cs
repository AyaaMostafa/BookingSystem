using Microsoft.AspNetCore.Identity;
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
        public ApplicationUserMapping()
        {
            Mapper.Register<RegisterCommand, ApplicationUser>(x=> new ApplicationUser
            {
                UserName = x.Username,
                Email = x.Email,
                TenantId = x.TenantId
            });
        }
    }
}
