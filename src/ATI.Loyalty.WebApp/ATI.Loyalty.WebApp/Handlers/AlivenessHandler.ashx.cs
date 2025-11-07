using ATI.Loyalty.Common.Data2.Models;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Handler for aliveness check endpoint.
    /// </summary>
    public class AlivenessHandler : IHttpHandler
    {
        public bool IsReusable => false;
        public AlivenessHandler()
        {
        }
        /// <summary>
        /// Process the aliveness check request.
        /// </summary>
        /// <returns></returns>
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            try
            {
                LoggingManager.WriteInfo("Aliveness check successful.");
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(
                    new ApiResponseModel<string>("Aliveness check successful.", (int)HttpStatusCode.OK)
                ));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                context.Response.Write("{\"success\":false,\"error\":\"Internal Server Error\"}");
            }

        }
    }

}