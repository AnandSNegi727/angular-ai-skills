using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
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
        private readonly string _secret = ConfigurationManager.AppSettings["Oidc:Secret"];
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

            LogOidc(
                "ConfigureAuth.Start",
                string.Format(
                    "ClientId={0}; Authority={1}; RedirectUri={2}; PostLogoutRedirectUri={3}; ResponseType={4}; Scope={5}; CookieName={6}; AppTimeout={7}; DefaultExtraMinutes={8}; CookieTimeoutMinutes={9}",
                    _clientId,
                    _authority,
                    _redirectUri,
                    _postLogoutRedirectUri,
                    _responseType,
                    _scope,
                    _cookieName,
                    appTimeoutMinutes,
                    DefaultTimeInMinAdd,
                    cookieTimeoutMinutes));
            app.SetDefaultSignInAsAuthenticationType(_signInAsAuthenticationType);
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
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
                    RedirectToIdentityProvider = SetIdTokenHintOnLogout,
                    MessageReceived = LogMessageReceived,
                    AuthenticationFailed = LogAuthenticationFailed
                },
                ProtocolValidator = dd,

            });

            LogOidc("ConfigureAuth.End", "OWIN cookie and OpenID Connect middleware configured.");

        }

        //Set the id_token_hint parameter during logout so that
        // IdentityServer can safely redirect back here after
        // logout.Unlike.NET Core authentication handler, the Owin
        // middleware doesn't do this automatically.
        private async Task SetIdTokenHintOnLogout(
            RedirectToIdentityProviderNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            LogOidc("RedirectToIdentityProvider", SummarizeProtocolMessage(notification.ProtocolMessage));
            if (notification.ProtocolMessage.PostLogoutRedirectUri != null)
            {
                var auth = await notification.OwinContext.Authentication.AuthenticateAsync(_signInAsAuthenticationType);
                string idToken = string.Empty;
                if (auth != null && auth.Properties.Dictionary.TryGetValue("id_token", out idToken))
                {
                    LogOidc(
                        "SetIdTokenHintOnLogout",
                        string.Format(
                            "Auth cookie found. IdTokenLength={0}; RedirectUri={1}; State={2}",
                            string.IsNullOrEmpty(idToken) ? 0 : idToken.Length,
                            notification.ProtocolMessage.PostLogoutRedirectUri,
                            notification.ProtocolMessage.State));
                    notification.ProtocolMessage.IdTokenHint = idToken;
                }
                else
                {
                    LogOidc(
                        "SetIdTokenHintOnLogout",
                        string.Format(
                            "Auth cookie/id_token not found. RedirectUri={0}; State={1}",
                            notification.ProtocolMessage.PostLogoutRedirectUri,
                            notification.ProtocolMessage.State));
                }
            }
            else
            {
                LogOidc(
                    "SetIdTokenHintOnLogout",
                    string.Format(
                        "PostLogoutRedirectUri is blank. RequestType={0}; IssuerAddress={1}",
                        notification.ProtocolMessage == null ? string.Empty : notification.ProtocolMessage.RequestType.ToString(),
                        notification.ProtocolMessage == null ? string.Empty : notification.ProtocolMessage.IssuerAddress));
            }
        }

        private Task LogMessageReceived(
            MessageReceivedNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            LogOidc("MessageReceived", SummarizeProtocolMessage(notification.ProtocolMessage));
            return Task.FromResult(0);
        }

        private Task LogAuthenticationFailed(
            AuthenticationFailedNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            LogOidc(
                "AuthenticationFailed",
                string.Format("{0}; Exception={1}", SummarizeProtocolMessage(notification.ProtocolMessage), notification.Exception));
            return Task.FromResult(0);
        }

        private static void LogOidc(string stage, string message)
        {
            LoggingManager.WriteInfo(string.Format("[LogoutSync][WebApp][StartupAuth][{0}] {1}", stage, message));
        }

        private static string SummarizeProtocolMessage(OpenIdConnectMessage message)
        {
            if (message == null)
            {
                return "ProtocolMessage=null";
            }

            return string.Format(
                "RequestType={0}; IssuerAddress={1}; RedirectUri={2}; PostLogoutRedirectUri={3}; State={4}; Error={5}; ErrorDescription={6}; HasIdTokenHint={7}; Code={8}",
                message.RequestType,
                message.IssuerAddress,
                message.RedirectUri,
                message.PostLogoutRedirectUri,
                Truncate(message.State),
                message.Error,
                Truncate(message.ErrorDescription),
                !string.IsNullOrWhiteSpace(message.IdTokenHint),
                Truncate(message.Code));
        }

        private static string Truncate(string value, int maxLength = 256)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, maxLength) + "...";
        }
    }
}
