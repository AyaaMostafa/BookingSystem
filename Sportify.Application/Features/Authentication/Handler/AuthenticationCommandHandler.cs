using MediatR;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.Authentication;
using Sportify.Application.Features.Authentication.Models;
using Sportify.Application.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Features.Authentication.Handler
{
    public class AuthenticationCommandHandler : IRequestHandler<LoginCommand, Response<AuthenticationDto>>
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationCommandHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public Task<Response<AuthenticationDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var login = _authenticationService.LoginAsync(request.Email, request.Password);
            return login;
        }
    }
}
