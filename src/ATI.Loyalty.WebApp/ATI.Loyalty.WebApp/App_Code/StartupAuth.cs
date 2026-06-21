using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Notifications;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp
{
    public partial class Startup
    {
        private readonly string _clientId = ConfigurationManager.AppSettings["Oidc:ClientId"];
        private readonly string _redirectUri = ConfigurationManager.AppSettings["Oidc:RedirectUri"];
        private readonly string _scope = ConfigurationManager.AppSettings["Oidc:Scope"];
        private readonly string _authority = ConfigurationManager.AppSettings["Oidc:Authority"];
        private readonly string _postLogoutRedirectUri = ConfigurationManager.AppSettings["Oidc:PostLogoutRedirectUri"];
        private readonly string _responseType = ConfigurationManager.AppSettings["Oidc:ResponseType"];
        private readonly string _authenticationType = ConfigurationManager.AppSettings["Oidc:AuthenticationType"];
        private readonly string _signInAsAuthenticationType = ConfigurationManager.AppSettings["Oidc:SignInAsAuthenticationType"];
        private readonly string _cookieName = ConfigurationManager.AppSettings["Oidc:CookieName"];
        private readonly string _DefaultTimeInMinToBeAdd = ConfigurationManager.AppSettings["DefaultTimeInMinToBeAdd"];
        protected void ConfigureAuth(IAppBuilder app)
        {
            int DefaultTimeInMinAdd;
            if(!int.TryParse(_DefaultTimeInMinToBeAdd, out DefaultTimeInMinAdd))
            {
                DefaultTimeInMinAdd = 60;//The default value, in minutes, to be appended to the default web application timeout value when IDS is activated
            }
            ConfigInfo info = ConfigDetailsDAL.Get("AppTimeOut");

            int appTimeoutMinutes = info == null || info.AppTimeOut <= 0
                ? DefaultTimeInMinAdd
                : info.AppTimeOut;

            int cookieTimeoutMinutes = appTimeoutMinutes + DefaultTimeInMinAdd;

            app.SetDefaultSignInAsAuthenticationType(_signInAsAuthenticationType);
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                // Keep the WebApp auth cookie alive longer than the interactive timeout so
                // federated logout can still send an id_token_hint after a passive timeout.
                AuthenticationType = _signInAsAuthenticationType,
                ExpireTimeSpan = TimeSpan.FromMinutes(cookieTimeoutMinutes),
                SlidingExpiration = false,
                CookieName = string.IsNullOrWhiteSpace(_cookieName) ? "ATI.Loyalty.WebApp.Auth" : _cookieName,
                CookieSameSite=Microsoft.Owin.SameSiteMode.None,
                CookieSecure = CookieSecureOption.Always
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
            if (notification.ProtocolMessage.RequestType == OpenIdConnectRequestType.Logout)
            {
                string postLogoutRedirectUri = WebAppPageHelper.GetPostIdsLogoutCallbackUrl(
                    notification.OwinContext.Request.Uri,
                    notification.OwinContext.Request.PathBase.Value);

                if (!string.IsNullOrWhiteSpace(postLogoutRedirectUri))
                {
                    notification.ProtocolMessage.PostLogoutRedirectUri = postLogoutRedirectUri;
                }
            }

            if (notification.ProtocolMessage.PostLogoutRedirectUri != null)
            {
                var auth = await notification.OwinContext.Authentication.AuthenticateAsync(_signInAsAuthenticationType);
                string idToken = string.Empty;
                if (auth != null && auth.Properties.Dictionary.TryGetValue("id_token", out idToken))
                {
                    notification.ProtocolMessage.IdTokenHint = idToken;
                }
            }
        }
    }
}
