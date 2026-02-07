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
           var applicationUser = Mapping.Mapper.Map<RegisterCommand, Domain.Entities.ApplicationUser>(request);
            return await _applicationUserService.Register(applicationUser, request.Password);
        }

        public async Task<Response<string>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            return await _applicationUserService.ConfirmEmail(request.UserId, request.Code);
        }
    }
}
