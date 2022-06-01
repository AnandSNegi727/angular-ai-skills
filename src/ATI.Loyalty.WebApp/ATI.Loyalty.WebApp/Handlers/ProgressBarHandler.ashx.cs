using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BUSINESS.Utitlity.ProgressBar;
using HALoPBServerControl;

namespace ATI.Loyalty.WebApp.Handlers
{
    /// <summary>
    /// Summary description for ProgressBarHandler
    /// </summary>
    public class ProgressBarHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            string guid = context.Request["ProgressBarGuid"];
            //WCFService.Model.ProcessStatus processStatus = null;
            IProgressBar _progressBar = new ProgressBar();
            var processStatus = _progressBar.GetProcessPercentage(Guid.Parse(guid));
            
            var progressBarStatus = new HALoProgressBarStatus(DateTime.Now, 0, 100);
            if (processStatus != null)
            {
                progressBarStatus = new HALoProgressBarStatus(context.Request["ProcessDateTime"],
                    context.Request["DatetimeFormat"], processStatus.ProcessedCount, processStatus.TotalCount);
                progressBarStatus.MsgText =
                    (Math.Round(Convert.ToDouble(processStatus.ProcessedCount) / processStatus.TotalCount * 100, 2,
                        MidpointRounding.AwayFromZero)) + "%(" + processStatus.ProcessedCount + "/" +
                    processStatus.TotalCount + ") " + progressBarStatus.ElapsedTimeStr;
            }
            context.Response.ContentType = "text/xml";
            context.Response.Write(progressBarStatus.Serialize().OuterXml);
            context.Response.Flush();
        }

        public bool IsReusable
        {
            // Return false in case your Managed Handler cannot be reused for another request.
            // Usually this would be false in case you have some state information preserved per request.
            get { return true; }
        }
    }
}