using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.IService
{
    public interface IApplicationUserService
    {
        public Task<Response<ApplicationUserDto>> Register(ApplicationUser applicationUser, string password);
        public Task<Response<string>> ConfirmEmail(string userId, string code);


    }
}
