using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Microsoft.Owin.Extensions;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Notifications;
using Microsoft.Owin.Security.OpenIdConnect;
using Microsoft.Owin.Security;
using Owin;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;
using System.Configuration;
using System.Web;
using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.WebApp.App_Constants;

namespace ATI.Loyalty.WebApp
{
    public partial class Startup
    {
        private readonly string _clientId = ConfigurationManager.AppSettings["Oidc:ClientId"];
        private readonly string _secret = ConfigurationManager.AppSettings["Oidc:Secret"];
        private readonly string _redirectUri = ConfigurationManager.AppSettings["Oidc:RedirectUri"];
        private readonly string _scope = ConfigurationManager.AppSettings["Oidc:Scope"];
        private readonly string _authority = ConfigurationManager.AppSettings["Oidc:Authority"];
        private readonly string _postLogoutRedirectUri = ConfigurationManager.AppSettings["Oidc:PostLogoutRedirectUri"];
        private readonly string _responseType = ConfigurationManager.AppSettings["Oidc:ResponseType"];
        private readonly string _authenticationType = ConfigurationManager.AppSettings["Oidc:AuthenticationType"];
        private readonly string _signInAsAuthenticationType = ConfigurationManager.AppSettings["Oidc:SignInAsAuthenticationType"];

        protected void ConfigureAuth(IAppBuilder app)
        {
            app.SetDefaultSignInAsAuthenticationType(_signInAsAuthenticationType);
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                AuthenticationType = _signInAsAuthenticationType,
                ExpireTimeSpan = TimeSpan.FromMinutes(10),
                SlidingExpiration = false,
                CookieName = "idsrv.session"
            });

            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
            OpenIdConnectProtocolValidator dd = new OpenIdConnectProtocolValidator()
            {
                RequireNonce = false,
                RequireState = false,
                RequireStateValidation = false
            };
            app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
            {

                AuthenticationType = _authenticationType,
                SignInAsAuthenticationType = _signInAsAuthenticationType,

                Authority = _authority,

                ClientId = _clientId,
                //ClientSecret = _secret,

                RedirectUri = _redirectUri,
                PostLogoutRedirectUri = _postLogoutRedirectUri,

                ResponseType = _responseType,

                TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false
                },
                Scope = _scope,
                UseTokenLifetime = false,
                SaveTokens = true,
                RedeemCode = true,
                UsePkce = true,
                Notifications = new OpenIdConnectAuthenticationNotifications
                {
                    RedirectToIdentityProvider = SetIdTokenHintOnLogout
                },
                ProtocolValidator = dd,

            });


        }

        //Set the id_token_hint parameter during logout so that
        // IdentityServer can safely redirect back here after
        // logout.Unlike.NET Core authentication handler, the Owin
        // middleware doesn't do this automatically.
        private async Task SetIdTokenHintOnLogout(
            RedirectToIdentityProviderNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            if (notification.ProtocolMessage.PostLogoutRedirectUri != null)
            {
                var auth = await notification.OwinContext.Authentication.AuthenticateAsync("cookies");
                string idToken = string.Empty;
                if (auth != null && auth.Properties.Dictionary.TryGetValue("id_token", out idToken))
                {
                    notification.ProtocolMessage.IdTokenHint = idToken;
                }
                else
                {
                    string idTokenFromCache = CacheHelper.CacheManager.Get<string>(AppConstants.IDToken_key);
                    notification.ProtocolMessage.IdTokenHint = idTokenFromCache;                    
                }
            }
        }
    }
}
