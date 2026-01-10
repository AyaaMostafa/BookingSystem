using MediatR;
using Sportify.Application.Bases;
using Sportify.Application.DTOs.ApplicationUser;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Application.Features.ApplicationUser.Models
{
    public class RegisterCommand : IRequest<Response<ApplicationUserDto>>
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Guid TenantId { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

    }
}
