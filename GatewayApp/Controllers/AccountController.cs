using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GatewayApp.Controllers
{
    public class AccountController : Controller
    {
        public async Task<IActionResult> Login()
        {
            var redirectUrl = Url.Content("~/");

            // Issue the OIDC challenge
            await HttpContext.ChallengeAsync(
                OpenIdConnectDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = redirectUrl });

            return new EmptyResult();
        }

        public async Task<IActionResult> Logout()
        {
            var callbackUrl = Url.Content("~/"); // URL to return to after sign out

            // Sign out from both the cookie scheme and the OIDC scheme
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignOutAsync(
                OpenIdConnectDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = callbackUrl });

            return new EmptyResult();
        }
    }
}
