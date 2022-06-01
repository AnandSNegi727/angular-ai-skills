using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class CardImageZoomHandler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["sessionBytesZoom"] != null)
            {
                byte[] byteimage = (Byte[])Session["sessionBytesZoom"];
                Session["sessionBytesZoom"] = null;
                Response.ContentType = "image/jpg";
                Response.BinaryWrite(byteimage);
                //Response.End();
                //Response.Redirect(
                //Response.Clear(); 

            }
        }
    }
}
