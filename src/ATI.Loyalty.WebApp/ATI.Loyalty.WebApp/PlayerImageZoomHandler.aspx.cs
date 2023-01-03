using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerImageZoomHandler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["PlayerBytesZoom"] != null)
            {
                byte[] byteimage = (Byte[])Session["PlayerBytesZoom"];
                Session["PlayerBytesZoom"] = null;
                Response.ContentType = "image/jpg";
                Response.BinaryWrite(byteimage);
                //Response.Clear(); 
            }
        }
    }
}
