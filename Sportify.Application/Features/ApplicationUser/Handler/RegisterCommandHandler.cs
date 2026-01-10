using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.Features.ApplicationUser.Models;
using Sportify.Application.IService;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Features.ApplicationUser.Handler
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Response<ApplicationUserDto>>
    {
        private readonly IApplicationUserService _applicationUserService;

        public RegisterCommandHandler(IApplicationUserService applicationUserService)
        {
            _applicationUserService = applicationUserService;
        }

        public async Task<Response<ApplicationUserDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var applicationUser = new Domain.Entities.ApplicationUser
            {
                UserName = request.Username,
                Email = request.Email,
                
            };
            return await _applicationUserService.Register( applicationUser, request.Password);
        }
    }
}
