using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerImageHandle1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["PlayerBytes"] != null)
                {
                    byte[] byteimage = (Byte[])Session["PlayerBytes"];
                    Session["PlayerBytes"] = null;
                    Response.BinaryWrite(byteimage);
                    Response.End();
                }

            }
            catch (Exception)
            {

            }
        }
    }
}
