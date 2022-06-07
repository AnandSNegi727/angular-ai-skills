using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Web.SessionState;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Summary description for $codebehindclassname$
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ImageHandler : IHttpHandler,IReadOnlySessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            if (context.Session["sessionBytes"] != null)
            {
                byte[] byteimage = (Byte[])context.Session["sessionBytes"];
                context.Response.BinaryWrite(byteimage);
                context.Session["sessionBytes"] = null;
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
