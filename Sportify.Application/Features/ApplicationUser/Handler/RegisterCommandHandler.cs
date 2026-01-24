using AutoMapper;
using MediatR;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.Features.ApplicationUser.Models;
using Sportify.Application.IService;
using Sportify.Application.Mapping;
using Sportify.Application.Services;


namespace Sportify.Application.Features.ApplicationUser.Handler
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Response<ApplicationUserDto>>
                                        , IRequestHandler<ConfirmEmailCommand, Response<string>>
    {
        private readonly IApplicationUserService _applicationUserService;
     

        public RegisterCommandHandler(IApplicationUserService applicationUserService)
        {
            _applicationUserService = applicationUserService;
            
        }

        public async Task<Response<ApplicationUserDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
           var applicationUser = ApplicationUserMapping.userMapper(request);
            return await _applicationUserService.Register(applicationUser, request.Password);
        }

        public Task<Response<string>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
          _applicationUserService.ConfirmEmail(request.UserId, request.Code);
            return Task.FromResult(Response<string>.Success("Email confirmed successfully.", "Email confirmed successfully."));
        }
    }
}
