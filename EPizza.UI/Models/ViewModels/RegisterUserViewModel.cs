using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace EPizza.UI.Models.ViewModels
{
    public class RegisterUserViewModel
    {

        [MinLength(5,ErrorMessage = "Name should be of atleast 5 charatcers of length")]
        [MaxLength(50, ErrorMessage = "Name should be of maximum 50 charatcers of length")]
        public string Name { get; set; } = default!;

        [EmailAddress(ErrorMessage ="Should be valid email address")]
        public string Email { get; set; } = default!;

        [MinLength(5, ErrorMessage = "Password should be of atleast 5 charatcers of length")]
        [MaxLength(50, ErrorMessage = "Password should be of maximum 50 charatcers of length")]
        public string Password { get; set; } = default!;

        [Compare("Password",ErrorMessage ="Password and Confirm Password should be same")]
        public string ConfirmPassword { get; set; } = default!;

        public string PhoneNumber { get; set; } = default!;

    }
}
