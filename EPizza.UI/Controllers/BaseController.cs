using EPizza.UI.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EPizza.UI.Controllers
{
    public class BaseController : Controller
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
                    };
                }
                return null;
            }
        }


    }
}
