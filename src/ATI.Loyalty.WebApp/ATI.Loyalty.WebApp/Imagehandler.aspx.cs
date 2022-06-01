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
    public partial class Imagehandler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["sessionBytes"] != null)
                {
                    byte[] byteimage = (Byte[])Session["sessionBytes"];
                    Session["sessionBytes"] = null;
                    Response.BinaryWrite(byteimage);
                    //Response.Clear(); 
                    
                }
               
            }
            catch (Exception)
            {
                
            }

        }
    }
}
