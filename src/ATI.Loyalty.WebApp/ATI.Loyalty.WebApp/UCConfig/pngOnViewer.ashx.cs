using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Summary description for pngViewer
    /// </summary>
    public class pngOnViewer : IHttpHandler, IReadOnlySessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session["OnIconBytes"] != null)
            {
                byte[] byteimage = (Byte[])context.Session["OnIconBytes"];
                context.Response.BinaryWrite(byteimage);
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}