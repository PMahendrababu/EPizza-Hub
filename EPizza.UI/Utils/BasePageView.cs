using Microsoft.AspNetCore.Mvc.Razor;
using System.Security.Claims;

namespace EPizza.UI.Utils
{
    public abstract class BasePageView<TModel> : RazorPage<TModel>
    {

        protected UserModel? CurrentUser
        {

            get
            {
                if (User.Claims.Any())
                {
                    string email = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Email)!.Value;
                    string name = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)!.Value;
                    string userId = User.Claims.FirstOrDefault(x => x.Type == "UserId")!.Value;

                    return new UserModel
                    {
                        UserId = Convert.ToInt32(userId),
                        Email = email,
                        UserName = name,
                        PhoneNumber = "8989898989"
                    };
                }
                return null;
            }
        }

    }



    public class UserModel
    {
        public string Email { get; set; } = default!;

        public int UserId { get; set; } = default!;

        public string UserName { get; set; } = default!;

        public string PhoneNumber { get; set; }
    }
}
