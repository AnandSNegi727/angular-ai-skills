using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.Common.Shared;
using dbUtility = ATI.Loyalty.Common.Shared.Utilities.DBUtil;
using System.Text;
using ATI.Loyalty.WebApp.UserControls;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPatronAccount : BaseUserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                var enrollPlayer = (EnrollNewPlayer)this.Page;
                enrollPlayer.CloseViewPatron();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOK_Click", "ucPatronAccount", ex.Message);
            }
        }

        protected void bntCancelOpen_Click(object sender, EventArgs e)
        {
            try
            {
                var enrollPlayer = (EnrollNewPlayer)this.Page;
                enrollPlayer.CancelAndOpenAccount(Convert.ToInt64(hndPlayerId.Value), "PatronAccount", hndUniversalPlayerID.Value);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("bntCancelOpen_Click", "ucPatronAccount", ex.Message);
            }
        }

        public void BindPlayerDetails(long playerID)
        {
            try
            {
                DataSet ds = EnrollmentDAL.GetDuplicateAccountDetail(playerID);

                string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;

                if (dbUtility.HasData(ds))
                {
                    hndUniversalPlayerID.Value = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.UNIVERSAL_PLAYER_ID], string.Empty);
                    lblPatronAccount.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.UNIVERSAL_PLAYER_ID], string.Empty);
                    lblName.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.PLAYER_NAME], string.Empty);
                    lbldob.Text = dbUtility.Parse<DateTime>(ds.Tables[0].Rows[0][GlobalConstants.BIRTHDATE]).ToString(GlobalConstants.MM_DD_YYYY_DateFormat);
                    lblGender.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.GENDER], string.Empty);
                    lblIdentification.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.IDENTIFICATION_TYPE], string.Empty) + (string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.IDENTIFICATION_TYPE])) ? "" : " - ") + EncryptionUtil.Decrypt(Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.ID_NUMBER]), decryptionKey);
                    lblAddress.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.ADDRESS], string.Empty);
                    lblTier.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.TIER_NAME], string.Empty);
                    lblTelephone.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.TELEPHONE], string.Empty);
                    lblEmailType.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.EMAIL], string.Empty);
                    lblSocialNetwork.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.SOCIAL_NETWORK], string.Empty);
                    lblSms.Text = dbUtility.Parse<string>(ds.Tables[0].Rows[0][GlobalConstants.SMS], string.Empty);
                    lblAccountStatus.Text = CommonMethods.GetAccountStatusString(ds.Tables[0].Rows[0]);
                    hndPlayerId.Value = playerID.ToString();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }
    }
}