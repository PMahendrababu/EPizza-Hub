using System.ComponentModel.DataAnnotations;

namespace EPizza.Application.DTOs.Request
{
    public class CreateUserRequestDto
    {
        [MinLength(5,ErrorMessage ="Name should be of atleast 5 characters of length.")]
        public string Name { get; set; } = default!;
        
        [EmailAddress(ErrorMessage ="Email should be of valid format")]
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string PhoneNumber {  get; set; } = default!;
    }
}
