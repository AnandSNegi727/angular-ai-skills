using System;
using System.Web;
using System.Web.SessionState;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Summary description for PreviewImage
    /// </summary>
    public class PreviewImage : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            try
            {
                var file = context.Request.Files[0];
                if (file != null)
                {
                    string path = context.Server.MapPath("~/TempHostImages");
                    if (file.FileName.LastIndexOf('\\') > -1)
                    {
                        path = path +
                           file.FileName.Substring(file.FileName.LastIndexOf('\\'),
                               (file.FileName.Length - file.FileName.LastIndexOf('\\')));
                    }
                    else
                    {
                        path = path + "/" + file.FileName;
                    }
                    context.Session["UploadedHostImage"] = path;
                    file.SaveAs(path);

                    context.Response.Write(file.FileName);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ProcessRequest", "PreviewImage", ex.Message);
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