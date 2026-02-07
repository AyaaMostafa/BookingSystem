using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using Sportify.Application.IService;
using Sportify.Application.Mapping;
using Sportify.Application.Shared.Services;
using Sportify.Domain.Entities;
using Sportify.Domain.ServiceModels;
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
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly EmailService _emailService;
        private readonly IUrlHelper _urlHelper;

        public ApplicationUserService(UserManager<ApplicationUser> userManager, IHttpContextAccessor contextAccessor, EmailService emailService, IUrlHelper urlHelper)
        {
            _userManager = userManager;
            _contextAccessor = contextAccessor;
            _emailService = emailService;
            _urlHelper = urlHelper;
        }

        public async Task<Response<string>> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
                return Response<string>.BadRequest("User ID and code are required.");

            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return Response<string>.BadRequest("User not found.");

                var result = await _userManager.ConfirmEmailAsync(user, code);

                if (result.Succeeded)
                {
                    return Response<string>.Success("Email confirmed successfully.", "Email confirmed successfully.");
                }
                else
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return Response<string>.BadRequest($"Email confirmation failed: {errors}");
                }
            }
            catch (Exception ex)
            {
                return Response<string>.BadRequest($"An error occurred: {ex.Message}");
            }
        }
        public async Task<Response<ApplicationUserDto>> Register(ApplicationUser applicationUser, string password)
        {
            var currentUser = await _userManager.FindByEmailAsync(applicationUser.Email);
            if (currentUser != null)
                return Response<ApplicationUserDto>.BadRequest("User with this email already exists.");

            try
            {
                var result = await _userManager.CreateAsync(applicationUser, password);
                if (result.Succeeded)
                {
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(applicationUser);

                    var request = _contextAccessor.HttpContext!.Request;
                    var returnUrl = request.Scheme + "://" + request.Host +
                                   _urlHelper.Action("ConfirmEmail", "ApplicationUser",
                                   new { userId = applicationUser.Id, code = code });

                    var message = $"To confirm your email, click this link: <a href='{returnUrl}'>Confirm Email</a>";

                    await _emailService.SendEmail(new EmailModel
                    {
                        Email = applicationUser.Email,
                        Subject = "Confirm your email",
                        Message = message
                    });

                    var userDto = Mapping.Mapper.Map<ApplicationUser, ApplicationUserDto>(applicationUser);
                    return Response<ApplicationUserDto>.Success(userDto, "User registered successfully.");
                }
                else
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return Response<ApplicationUserDto>.BadRequest($"User registration failed: {errors}");
                }
            }
            catch (Exception ex)
            {
                return Response<ApplicationUserDto>.BadRequest($"An error occurred while registering the user: {ex.Message}");
            }
        }
    }
    }
