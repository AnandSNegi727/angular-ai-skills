using System;
using System.Web;

namespace ATI.Loyalty.WebApp.PBServerControl.LoyaltyPBHandler
{
    public class LoyaltyProgressBarHandler : IHttpHandler
  {
    public bool IsReusable
    {
      get
      {
        return true;
      }
    }

    public void ProcessRequest(HttpContext context)
    {
      int num = Convert.ToInt32(context.Request["Percentage"]);
      LoyaltyProgressBarStatus progressBarStatus = new LoyaltyProgressBarStatus(new DateTime(2010, 9, 16, 11, 29, 40), num + 1, 100, (string) (object) (num + 1) + (object) "%");
      context.Response.ContentType = "text/xml";
      if (progressBarStatus != null)
        context.Response.Write(progressBarStatus.Serialize().OuterXml);
      context.Response.Flush();
    }
  }
}
