using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Models
{
    public class UserDomain
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Password { get; set; } = default!;

        public string PhoneNumber { get; set; } = default!;

        public bool EmailConfirmed { get; set; } = true;


    }
}
