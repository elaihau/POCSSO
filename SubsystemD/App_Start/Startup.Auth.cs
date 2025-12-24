using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using System.Threading.Tasks;

[assembly: OwinStartup(typeof(SubsystemD.Startup))]
namespace SubsystemD
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }

        public void ConfigureAuth(IAppBuilder app)
        {
            app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);

            //app.UseCookieAuthentication(new CookieAuthenticationOptions
            //{
            //    AuthenticationType = CookieAuthenticationDefaults.AuthenticationType,
            //    //LoginPath = new Microsoft.Owin.PathString("/Home"),
            //    CookieSecure = CookieSecureOption.Always
            //});
            app.UseCookieAuthentication(new CookieAuthenticationOptions());
            app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
            {
                ClientId = "bb3f1d2c-07e9-401b-83c8-d4ca1f39049b", // App ID under tenant
                Authority = "https://rectorg.ciamlogin.com/37732f73-a1ea-4579-b1d3-f803ecc294c1/v2.0", // Tenant ID of Rectorg
                RedirectUri = "https://localhost:44345/signin-oidc",
                ResponseType = "id_token",
                Scope = "openid profile email",
                //Notifications = new OpenIdConnectAuthenticationNotifications
                //{
                //    RedirectToIdentityProvider = n =>
                //    {
                //        // Force the login prompt / account selector
                //        n.ProtocolMessage.Prompt = "select_account";
                //        return Task.FromResult(0);
                //    }
                //},
                SignInAsAuthenticationType = CookieAuthenticationDefaults.AuthenticationType
            });
        }
    }
}
