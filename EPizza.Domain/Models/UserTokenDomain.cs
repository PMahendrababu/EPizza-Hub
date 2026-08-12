using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Domain.Models
{
    public class UserTokenDomain
    {
        public int UserId {  get; set; }

        public string AccessToken {  get; set; }

        public string RefreshToken {  get; set; }

        public DateTime? RefreshTokenExpiry { get; set; }
    }
}
