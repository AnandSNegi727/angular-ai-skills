using ATI.Loyalty.Common.Data2.Models;
using ATI.Loyalty.Common.Shared;
using Serilog;
using System;
using System.Configuration;
using System.Net;
using System.Web;
using System.Web.SessionState;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Handler for aliveness check endpoint.
    /// </summary>
    public class AlivenessHandler : IHttpHandler, IRequiresSessionState
    {
        private readonly ILogger _logger;

        private const string LOYALTY_UI_ORIGIN_APP_SETTING = "LoyaltyUi:Origin";
        private const string LOYALTY_UI_BASE_URL_APP_SETTING = "LoyaltyUi:BaseUrl";
        private const string LOYALTY_UI_LOGGED_OUT_URL_APP_SETTING = "LoyaltyUi:LoggedOutUrl";

        public bool IsReusable => false;

        public AlivenessHandler()
        {
            _logger = ContainerUnity.Resolve<ILogger>();
        }

        /// <summary>
        /// Processes the aliveness check request.
        /// </summary>
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            ApplyCorsHeaders(context);

            if (string.Equals(context.Request.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.End();
                return;
            }

            try
            {
                DateTime activityUtc = DateTime.UtcNow;
                string source = context.Request.QueryString["source"] ?? "unknown";

                string sessionId = context.Session != null
                    ? context.Session.SessionID
                    : string.Empty;

                bool hasUserSessionData = context.Session != null && context.Session["UserSessionData"] != null;
                bool hasLoginUserName = context.Session != null && context.Session["LoginUserName"] != null;
                bool hasDefaultProperty = context.Session != null && context.Session["DefaultProp"] != null;
                bool isNewSession = context.Session != null && context.Session.IsNewSession;

                if (context.Session != null)
                {
                    context.Session["LastActivityUtc"] = activityUtc;
                    context.Session["LastActivitySource"] = "LoyaltyUiHttpFallback:" + source;
                }

                _logger.Information(
                    "[HeartbeatSync][WebApp][Server][AlivenessHandler] HeartbeatReceived=True; Source={Source}; SessionId={SessionId}; HasUserSessionData={HasUserSessionData}; HasLoginUserName={HasLoginUserName}; HasDefaultProp={HasDefaultProp}; IsNewSession={IsNewSession}; LastActivityUtc={LastActivityUtc:o}; SessionSlid=True; Origin={Origin}; AllowedOrigin={AllowedOrigin}",
                    source,
                    sessionId,
                    hasUserSessionData,
                    hasLoginUserName,
                    hasDefaultProperty,
                    isNewSession,
                    activityUtc,
                    context.Request.Headers["Origin"],
                    GetLoyaltyUiAllowedOrigin());

                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(
                    new ApiResponseModel<string>(
                        string.Format(
                            "Aliveness check successful. HeartbeatReceived=True; Source={0}; SessionId={1}; HasUserSessionData={2}; HasLoginUserName={3}; HasDefaultProp={4}; IsNewSession={5}; LastActivityUtc={6:o}; SessionSlid=True",
                            source,
                            sessionId,
                            hasUserSessionData,
                            hasLoginUserName,
                            hasDefaultProperty,
                            isNewSession,
                            activityUtc),
                        (int)HttpStatusCode.OK)
                ));
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Exception during aliveness check");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                context.Response.Write("{\"success\":false,\"error\":\"Internal Server Error\"}");
            }
        }

        private static void ApplyCorsHeaders(HttpContext context)
        {
            string requestOrigin = context.Request.Headers["Origin"];
            string allowedOrigin = GetLoyaltyUiAllowedOrigin();

            if (!string.IsNullOrWhiteSpace(requestOrigin) &&
                !string.IsNullOrWhiteSpace(allowedOrigin) &&
                string.Equals(requestOrigin, allowedOrigin, StringComparison.OrdinalIgnoreCase))
            {
                SetResponseHeader(context, "Access-Control-Allow-Origin", requestOrigin);
                SetResponseHeader(context, "Access-Control-Allow-Credentials", "true");
                SetResponseHeader(context, "Vary", "Origin");
            }

            SetResponseHeader(context, "Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            SetResponseHeader(context, "Access-Control-Allow-Headers", "Content-Type, Accept, X-Requested-With");
        }

        private static void SetResponseHeader(HttpContext context, string name, string value)
        {
            context.Response.Headers.Remove(name);
            context.Response.Headers.Add(name, value);
        }

        private static string GetLoyaltyUiAllowedOrigin()
        {
            string configuredOrigin = ConfigurationManager.AppSettings[LOYALTY_UI_ORIGIN_APP_SETTING];

            if (!string.IsNullOrWhiteSpace(configuredOrigin))
            {
                return configuredOrigin.Trim().TrimEnd('/');
            }

            string configuredBaseUrl = ConfigurationManager.AppSettings[LOYALTY_UI_BASE_URL_APP_SETTING];

            if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
            {
                string originFromBaseUrl = GetOriginFromUrl(configuredBaseUrl);

                if (!string.IsNullOrWhiteSpace(originFromBaseUrl))
                {
                    return originFromBaseUrl;
                }
            }

            string configuredLoggedOutUrl = ConfigurationManager.AppSettings[LOYALTY_UI_LOGGED_OUT_URL_APP_SETTING];

            if (!string.IsNullOrWhiteSpace(configuredLoggedOutUrl))
            {
                string originFromLoggedOutUrl = GetOriginFromUrl(configuredLoggedOutUrl);

                if (!string.IsNullOrWhiteSpace(originFromLoggedOutUrl))
                {
                    return originFromLoggedOutUrl;
                }
            }

            return string.Empty;
        }

        private static string GetOriginFromUrl(string url)
        {
            Uri uri;

            if (Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri))
            {
                return uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
            }

            return string.Empty;
        }
    }
}
