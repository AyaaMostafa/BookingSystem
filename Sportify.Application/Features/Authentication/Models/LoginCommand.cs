using MediatR;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Features.Authentication.Models
{
    public class LoginCommand : IRequest<Response<AuthenticationDto>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
