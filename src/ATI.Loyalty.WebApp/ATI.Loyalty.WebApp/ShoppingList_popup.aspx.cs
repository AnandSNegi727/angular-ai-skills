using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using BUSINESS.Manager;

namespace ATI.Loyalty.WebApp
{
    public partial class ShoppingList_popup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BlankShoppingDetails blankShoppingDetails = new BlankShoppingDetails();
            if (Session["BlankShoppingDetails"] == null)
                return;
            else
                blankShoppingDetails = (BlankShoppingDetails)Session["BlankShoppingDetails"];

            if (blankShoppingDetails != null)
            {
                lblEventName.Text = blankShoppingDetails.EventName;
                lblpoint.Text = blankShoppingDetails.Points;
                lblDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");
                imgBarcode.ImageUrl = blankShoppingDetails.barCode;
                lblGuestName.Text = blankShoppingDetails.GuestFullName;
                LoadPropertyImageData(Convert.ToInt64(Session["DefaultProp"]));
            }
        }

        private void LoadPropertyImageData(long propertyId)
        {
            PropertyManager _propertymanager = new PropertyManager();
            PropertyImage propertyImageInfo = _propertymanager.GetPropertyImageByPropertyID(propertyId);

            if (propertyImageInfo == null)
            {
                imgLogo.Attributes.Add("src", "");
                return;
            }
            if (propertyImageInfo.PropImage == null) return;
            //Create Base64String from MemoryStream
            //Remember to add data:image/jpeg;base64
            string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(propertyImageInfo.PropImage));
            //Add attribute "src" to asp:image control and assign base64String as its value
            imgLogo.Attributes.Add("src", base64String);
        }
    }
}