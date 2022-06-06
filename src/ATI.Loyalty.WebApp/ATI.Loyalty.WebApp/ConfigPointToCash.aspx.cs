using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Doorman.Common;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigPointToCash : System.Web.UI.Page
    {
        #region PUBLIC DECLARATIONS
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        PointToCashDAL dal = new PointToCashDAL();
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                else
                {
                    objGroupPermission = new GroupPermissionInfo();
                    objSessionInfo = new SessionInfo();
                    objSessionInfo.LoginName = "TEST";
                }
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    adsgroup = Convert.ToString(Session["ADGroupList"]);
                    sb = Convert.ToString(Session["LoginProperties"]);
                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                }
                //bindHostPointToCashDetailsGrid();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration PointToCash", ex.Message);
            }
            lblMessage.Text = "";
        }

        private bool ValidPointToCash()
        {
            //if (IsValidInt(txtID, "PointToCash ID")) return false;

            foreach (ListViewDataItem x in LVTier.Items)
            {
                if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(((TextBox)x.FindControl("txtBasis")), "Basis", lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(((TextBox)x.FindControl("txtFactor")), "Factor", lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(((TextBox)x.FindControl("txtMinRedemptionTransValue")), "MinRedemptionTransValue", lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(((TextBox)x.FindControl("txtMaxRedemptionTransValue")), "MaxRedemptionTransValue", lblMessage)) return false;
                if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(((TextBox)x.FindControl("txtMaxDailyRedemptionValue")), "MaxDailyRedemptionValue", lblMessage)) return false;
            }
            return true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidPointToCash())
            {

                List<PointToCashTier> list = new List<PointToCashTier>();
                foreach (ListViewDataItem x in LVTier.Items)
                {
                    PointToCashTier one1 = new PointToCashTier();
                    one1.ID = Convert.ToInt64(((Label)x.FindControl("lblID")).Text);
                    one1.TierID = Convert.ToInt64(((Label)x.FindControl("lblTierID")).Text);
                    one1.Basis = Convert.ToDecimal(((TextBox)x.FindControl("txtBasis")).Text);
                    one1.Factor = Convert.ToDecimal(((TextBox)x.FindControl("txtFactor")).Text);
                    one1.MinRedemptionTransValue = Convert.ToDecimal(((TextBox)x.FindControl("txtMinRedemptionTransValue")).Text);
                    one1.MaxRedemptionTransValue = Convert.ToDecimal(((TextBox)x.FindControl("txtMaxRedemptionTransValue")).Text);
                    one1.MaxDailyRedemptionValue = Convert.ToDecimal(((TextBox)x.FindControl("txtMaxDailyRedemptionValue")).Text);
                    one1.Active = true;
                    one1.UpdatedBy = objSessionInfo.LoginName;
                    list.Add(one1);
                }
                bool result = dal.SavePointToCashTierList(list);
                if (result)
                {
                    lblMessage.Text = "PointToCash Updated";
                }
                else
                {
                    lblMessage.Text = "Failed to save";
                }

                /*if (!dal.SavePointToCashTierList(list))
                {
                    lblMessage.Text = "Cannot save tier configurations!";
                    return;
                }*/

            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LVTier.DataBind();
        }
    }
}