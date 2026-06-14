using Ati.Buckets.Gateway.Client;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Configuration;
using System.Web;
using System.Web.SessionState;
using ATI.Loyalty.Common.Data2.Helper;
using Serilog;
using ATI.EAPI.Framework.Http.HealthChecks;
using Unity.Injection;
using Unity.Lifetime;

namespace ATI.Loyalty.WebApp
{
    public class Global : System.Web.HttpApplication, IReadOnlySessionState
    {
        private const string LOYALTY_UI_ORIGIN_APP_SETTING = "LoyaltyUi:Origin";
        private const string LOYALTY_UI_LOGGED_OUT_URL_APP_SETTING = "LoyaltyUi:LoggedOutUrl";

        #region CACHE REFRESH

        private static DateTime dtLastCacheRefresh = DateTime.Now;
        public static readonly ConfigDisplayName DisplayName = ConfigDetailsDAL.GetConfigDisplayName();
        public static readonly string TierDisplayName = ConfigDetailsDAL.Get("TierDisplayName").TierDisplayName ?? "Tier";

        #endregion CACHE REFRESH

        protected void Application_Start(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
            if (!ContainerUnity.IsRegistered<IRepositoryHelper>())
                ContainerUnity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));

            if (!ContainerUnity.IsRegistered<ILogger>())
                ContainerUnity.RegisterInstance<ILogger>(LoggingManagerSerilog.Log);

            RegisterHealthCheckers(connectionString);
            getCachedObjects();
        }


        private void RegisterHealthCheckers(string connectionString)
        {
            var logger = ContainerUnity.Resolve<ILogger>();
            ApiClientConfiguration apiClientConfiguration = new ApiClientConfiguration(logger, connectionString);

            var apiUrls = new[]
            {
                apiClientConfiguration.GetBucketManagementApiAddress(),
                apiClientConfiguration.GetBackendApiAddress()
            };
            var sqlChecker = new SqlHealthChecker(connectionString, logger);
            ContainerUnity.RegisterInstance<IHealthChecker>("SqlHealthChecker", sqlChecker);

            var apiChecker = new MultiApiHealthChecker(apiUrls, logger);
            ContainerUnity.RegisterInstance<IHealthChecker>("MultiApiHealthChecker", apiChecker);

            ContainerUnity.RegisterInstance(new HealthCheckState());

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            try
            {
                ApplyLoyaltyUiCorsHeaders();

                if (string.Equals(Request.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase) && IsAllowedLoyaltyUiOriginRequest())
                {
                    Response.StatusCode = 200;
                    Response.End();
                    return;
                }

                TimeSpan refreshTimeSpan = new TimeSpan(0, 0, 0);

                if (StaticGlobalInfo.objConfigInfo != null)
                {
                    refreshTimeSpan = new TimeSpan(0, 0, StaticGlobalInfo.objConfigInfo.CacheRefreshTime);
                }

                var pathQuery = HttpContext.Current.Request.Url.PathAndQuery;
                var url = HttpContext.Current.Request.Url.ToString().ToLower();

                // Bug fix for MS SSRS Blank.gif 500 server error missing parameter IterationId
                // https://connect.microsoft.com/VisualStudio/feedback/details/556989/
                if (HttpContext.Current.Request.Url.PathAndQuery.Contains("/Reserved.ReportViewerWebControl.axd") &&
                 !String.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ResourceStreamID"]) &&
                    HttpContext.Current.Request.QueryString["ResourceStreamID"].ToLower().Equals("blank.gif"))
                {
                    Context.RewritePath(String.Concat(HttpContext.Current.Request.Url.PathAndQuery, @"&IterationId=0"));
                }

                DateTime NextCacheRefresh = dtLastCacheRefresh.Add(refreshTimeSpan);
                if (NextCacheRefresh <= DateTime.Now)
                {
                    getCachedObjects();

                    if (HttpContext.Current.Session != null && HttpContext.Current.Session["DefaultProp"] != null)
                    {
                        ConfigDetailsManager objPropConfig = new ConfigDetailsManager();
                        ConfigInfo objPropConfigInfoDtl = objPropConfig.GetConfigPropertyDetails(Convert.ToInt64(Context.Session["DefaultProp"]));
                        ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                        if (objPropConfigInfoDtl != null)
                        {
                            if (objPropConfigInfoDtl.AppTimeOut != 0)
                                objPropConfigInfo.AppTimeOut = objPropConfigInfoDtl.AppTimeOut;

                            if (objPropConfigInfoDtl.PwdExpNotifyPeriod != 0)
                                objPropConfigInfo.PwdExpNotifyPeriod = objPropConfigInfoDtl.PwdExpNotifyPeriod;

                            if (objPropConfigInfoDtl.MSGEXPPERIOD != 0)
                                objPropConfigInfo.MSGEXPPERIOD = objPropConfigInfoDtl.MSGEXPPERIOD;

                            if (objPropConfigInfoDtl.PRINTCARDLIMITEXCEED != 0)
                                objPropConfigInfo.PRINTCARDLIMITEXCEED = objPropConfigInfoDtl.PRINTCARDLIMITEXCEED;

                            if (objPropConfigInfoDtl.CARDPRINTTEMPLATE != null)
                                objPropConfigInfo.CARDPRINTTEMPLATE = objPropConfigInfoDtl.CARDPRINTTEMPLATE;
                            HttpContext.Current.Session["CofigInfo"] = objPropConfigInfo;
                            //  HttpContext.Current.Session["HybridCmsProperty"] = objPropConfigInfoDtl.HYBRID_CMS_PROPERTY;

                            ErrorLoggerDAL.ErrorLog("Session refreshing in Application_BeginRequest event of global.asax", "Property Id and App Time Out", Convert.ToString(Context.Session["DefaultProp"]) + "-" + objPropConfigInfoDtl.AppTimeOut.ToString());
                        }
                    }
                    dtLastCacheRefresh = DateTime.Now;
                }
            }
            catch (Exception)
            {
            }
        }

        private void ApplyLoyaltyUiCorsHeaders()
        {
            if (!IsAllowedLoyaltyUiOriginRequest())
            {
                return;
            }

            SetResponseHeader("Access-Control-Allow-Origin", Request.Headers["Origin"]);
            SetResponseHeader("Access-Control-Allow-Credentials", "true");
            SetResponseHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            SetResponseHeader("Access-Control-Allow-Headers", "Content-Type, Accept, X-Requested-With");
            SetResponseHeader("Vary", "Origin");
        }

        private void SetResponseHeader(string name, string value)
        {
            Response.Headers.Remove(name);
            Response.Headers.Add(name, value);
        }

        private bool IsAllowedLoyaltyUiOriginRequest()
        {
            string requestOrigin = Request.Headers["Origin"];
            string allowedOrigin = GetLoyaltyUiAllowedOrigin();

            return !string.IsNullOrWhiteSpace(requestOrigin) &&
                string.Equals(requestOrigin, allowedOrigin, StringComparison.OrdinalIgnoreCase);
        }

        private static string GetLoyaltyUiAllowedOrigin()
        {
            string configuredOrigin = ConfigurationManager.AppSettings[LOYALTY_UI_ORIGIN_APP_SETTING];

            if (!string.IsNullOrWhiteSpace(configuredOrigin))
            {
                return configuredOrigin.Trim().TrimEnd('/');
            }

            string configuredUrl = ConfigurationManager.AppSettings[LOYALTY_UI_LOGGED_OUT_URL_APP_SETTING];

            if (string.IsNullOrWhiteSpace(configuredUrl))
            {
                return string.Empty;
            }

            Uri loyaltyUiUri;
            if (Uri.TryCreate(configuredUrl, UriKind.Absolute, out loyaltyUiUri))
            {
                return loyaltyUiUri.GetLeftPart(UriPartial.Authority);
            }

            return string.Empty;
        }

        protected void Session_End(object sender, EventArgs e)
        {
            if (Context != null && Context.Session["DefaultProp"] != null)
            {
                ConfigDetailsManager objPropConfig = new ConfigDetailsManager();
                ConfigInfo objPropConfigInfoDtl = objPropConfig.GetConfigPropertyDetails(Convert.ToInt64(Context.Session["DefaultProp"]));
                ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                if (objPropConfigInfoDtl != null)
                {
                    if (objPropConfigInfoDtl.AppTimeOut != 0)
                        objPropConfigInfo.AppTimeOut = objPropConfigInfoDtl.AppTimeOut;

                    if (objPropConfigInfoDtl.PwdExpNotifyPeriod != 0)
                        objPropConfigInfo.PwdExpNotifyPeriod = objPropConfigInfoDtl.PwdExpNotifyPeriod;

                    if (objPropConfigInfoDtl.MSGEXPPERIOD != 0)
                        objPropConfigInfo.MSGEXPPERIOD = objPropConfigInfoDtl.MSGEXPPERIOD;

                    if (objPropConfigInfoDtl.PRINTCARDLIMITEXCEED != 0)
                        objPropConfigInfo.PRINTCARDLIMITEXCEED = objPropConfigInfoDtl.PRINTCARDLIMITEXCEED;

                    if (objPropConfigInfoDtl.CARDPRINTTEMPLATE != null)
                        objPropConfigInfo.CARDPRINTTEMPLATE = objPropConfigInfoDtl.CARDPRINTTEMPLATE;
                    Context.Session["CofigInfo"] = objPropConfigInfo;
                    ClearSession();
                    ErrorLoggerDAL.ErrorLog("Session refreshing in Session_End event of global.asax", "Property Id and App Time Out", Convert.ToString(Context.Session["DefaultProp"]) + "-" + objPropConfigInfoDtl.AppTimeOut.ToString());
                }
            }
        }

        private void getCachedObjects()
        {
            try
            {
                //For token refresh
                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                var _logger = LoggingManagerSerilog.Log;
                var _clientConfiguration = new ApiClientConfiguration(_logger, connectionString).GetClientConfiguration();
                var _baseApi = new BaseApiClient(_clientConfiguration, _logger);
                string token = _baseApi.GetOAuthToken();
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Error in getting token");
            }
            ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
            StaticGlobalInfo.objConfigInfo = objConfigDetailsManager.Get(string.Empty);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            if (exception != null)
            {
                LoggingManagerSerilog.Log.Error(exception.ToString(), GlobalConstants.ERROR);
                if (HttpContext.Current.Server != null)
                {
                    Response.Redirect("PageNotFound.aspx");
                }
            }
        }

        private void ClearSession()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            }
        }
    }
}
