using System;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class OptIn_Popup : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    btnPopupSave.Visible = objGroupPermission.ADDPLAYEROPTINS;
                }
            }
            catch { }
        }

        protected void btnPopupSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (ListViewItem one in ListView1.Items)
                {
                    HiddenField hidoptintypeid = (HiddenField)one.FindControl("hidOptInTypeID");
                    CheckBox chkActive = (CheckBox)one.FindControl("chkActive");
                    string UniversalPlayerID = Session["str_UniversalPlayerID"].ToString();
                    OptInDAL.USP_UC_PL_RegistrationOptins_Insert(UniversalPlayerID, Convert.ToInt32(hidoptintypeid.Value), chkActive.Checked);
                }
                lblMessage.Text = "Information Saved!";
            }
            catch {
                lblMessage.Text = "Error Saving!";
            }
        }
    }
}
