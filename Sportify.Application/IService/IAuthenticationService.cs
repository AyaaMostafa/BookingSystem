using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.DTOs.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.IService
{
    public interface IAuthenticationService
    {
        public Task<Response<AuthenticationDto>> LoginAsync(string email, string password);
       // public Task<Response<AuthenticationDto>> ForgetPassowrdHandler(string email);
        public Task<Response<AuthenticationDto>> ResetPasswordHandler(string email, string token, string newPassword);
    }
    }
