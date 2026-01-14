using AutoMapper;
using MediatR;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.Features.ApplicationUser.Models;
using Sportify.Application.IService;


namespace Sportify.Application.Features.ApplicationUser.Handler
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Response<ApplicationUserDto>>
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly IMapper _mapper;

        public RegisterCommandHandler(IApplicationUserService applicationUserService, IMapper mapper)
        {
            _applicationUserService = applicationUserService;
            _mapper = mapper;
        }

        public async Task<Response<ApplicationUserDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
           var applicationUser = _mapper.Map<Domain.Entities.ApplicationUser>(request);
            return await _applicationUserService.Register(applicationUser, request.Password);
        }
    }
}
