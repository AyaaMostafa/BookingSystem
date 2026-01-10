using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.IService;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Services
{
    internal class ApplicationUserService : IApplicationUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationUserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Response<ApplicationUserDto>> Register(ApplicationUser applicationUser, string password)
        {
            var currentUser = await _userManager.FindByEmailAsync(applicationUser.Email);
            if(currentUser != null)
                return Response<ApplicationUserDto>.BadRequest("User with this email already exists.");
            try
            {
                var result = await _userManager.CreateAsync(applicationUser, password);
                if(result.Succeeded)
                {
                    var userDto = new ApplicationUserDto
                    {
                        UserId = applicationUser.Id,
                        UserName = applicationUser.UserName,
                        Email = applicationUser.Email,
                    };
                    return Response<ApplicationUserDto>.Success(userDto, "User registered successfully.");
                }
                else
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return Response<ApplicationUserDto>.BadRequest(errors);
                }
            }
            catch (Exception)
            {

                return Response<ApplicationUserDto>.BadRequest("An error occurred while registering the user.");
            }


        }
    }
}
