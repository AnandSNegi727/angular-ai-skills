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
    public class pngOffViewer : IHttpHandler, IReadOnlySessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session["OffIconBytes"] != null)
            {
                byte[] byteimage = (Byte[])context.Session["OffIconBytes"];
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