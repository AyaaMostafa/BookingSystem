using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.Authentication;
using Sportify.Application.IService;
using Sportify.Application.Shared.Services;
using Sportify.Domain.Entities;
using Sportify.Domain.ServiceModels;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUrlHelper _urlHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmailService _emailService;
        private readonly JwtSettings _jwtSettings;

        public AuthenticationService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IUrlHelper urlHelper, IHttpContextAccessor httpContextAccessor, EmailService emailService, IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _urlHelper = urlHelper;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _jwtSettings = jwtSettings.Value;
        }

        //public async Task<Response<AuthenticationDto>> ForgetPassowrdHandler(string email)
        //{
        //    var user = await _userManager.FindByEmailAsync(email);
        //    if (user == null)
        //        return Response<AuthenticationDto>.NotFound("User with this email does not exist.");

           
        //}

        public async Task<Response<AuthenticationDto>> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Response<AuthenticationDto>.NotFound("User with this email does not exist.");
            if (!user.EmailConfirmed)
                return Response<AuthenticationDto>.BadRequest("Email is not confirmed.");
            var result = await _signInManager.PasswordSignInAsync(user, password, true, true);

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    return Response<AuthenticationDto>.BadRequest("User account is locked.");
               
                }
                return Response<AuthenticationDto>.BadRequest("Invalid credentials.");
            }
            var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

            var token = await generateJWTToken(user);
            var authenticationResult = new AuthenticationDto
            {
                UserId = user.Id.ToString(),
                Email = user.Email,
                UserName = user.UserName,
                AccessToken = token,
                IsConfirmed = user.EmailConfirmed,
                Role = role
            };

            return Response<AuthenticationDto>.Success(authenticationResult, "Login Successfully");


        }

        private async Task<string> generateJWTToken(ApplicationUser user)
        {
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),  

            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claim.Add(new Claim(ClaimTypes.Role, role));
            }
            var JwtToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpireDate),
                claims: claim,
               signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),
                    SecurityAlgorithms.HmacSha256));

            var accessToken =  new JwtSecurityTokenHandler().WriteToken(JwtToken);
            return accessToken;
        }

        public Task<Response<AuthenticationDto>> ResetPasswordHandler(string email, string token, string newPassword)
        {
            throw new NotImplementedException();
        }
    }
}
