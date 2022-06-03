using System;
using System.Diagnostics;
using System.Web;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class HostUploadEngine : System.Web.UI.Page
    {        
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        #region Assignment Upload
        #region Upload Engine - WebService
        [System.Web.Services.WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static object GetFileUploadStatus()
        {
            //Get the length of the file on disk and divide that by the length of the stream
            BatchUpload info = (BatchUpload)HttpContext.Current.Session["BatchUpload"];
            if (info != null && info.IsReady)
            {
                Int64 soFar = info.UploadedLength;
                Int64 total = info.ContentLength;
                Int64 percentComplete = (Int64)Math.Ceiling((double)soFar / (double)total * 100);
                Debug.WriteLine(percentComplete.ToString());
                return new
                {
                    percentComplete = percentComplete
                };
            }

            //Not ready yet
            return null;
        }

        [System.Web.Services.WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static object GetBatchProcessUploadStatus()
        {
            //Get the length of the file on disk and divide that by the length of the stream
            BatchUpload info = (BatchUpload)HttpContext.Current.Session["BatchUpload"];
            if (info != null && info.IsReady)
            {
                Int64 soFar = info.UploadedLength;
                Int64 total = info.ContentLength;
                Int64 percentComplete = (Int64)Math.Ceiling((double)soFar / (double)total * 100);                
                string fileName = string.Format("{0}", info.FileName);
                string downloadBytes = string.Format("{0} of {1} Bytes", soFar, total);
                return new
                {
                    percentComplete = percentComplete                   
                };
            }
            //Not ready yet
            return null;
        }

        [System.Web.Services.WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static object GetBatchUploadStatus()
        {
            //Get the length of the file on disk and divide that by the length of the stream
            BatchUpload info = (BatchUpload)HttpContext.Current.Session["BatchUpload"];
            if (info != null && info.IsReady)
            {
                Int64 soFar = info.UploadedLength;
                Int64 total = info.ContentLength;
                Int64 percentComplete = (Int64)Math.Ceiling((double)soFar / (double)total * 100);
                return new
                {
                    percentComplete = percentComplete
                };
            }
            //Not ready yet
            return null;
        }
        #endregion

        #endregion
    }
}