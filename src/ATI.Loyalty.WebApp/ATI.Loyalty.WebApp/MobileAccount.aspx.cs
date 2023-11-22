using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class MobileAccount : BasePage
    {
        private const string FlagTypeId = "FlagTypeID";
        private const string FlagTypeName = "FlagTypeName";
        private const string MobileAccountFlag = "MobileAccount";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    long playerId = 0;
                    int flagTypeId = 0;
                    if (Session["PlayerId"] != null)
                    {
                        playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    }
                    //DB Call to fetch the Mobile Activation date
                    PlayerStatusFlagsDAL playerStatusFlagsDAL = new PlayerStatusFlagsDAL();
                    DataSet dsStatus = playerStatusFlagsDAL.GetPlayerStatusFlagsList(playerId);
                    if (dsStatus != null && dsStatus.Tables.Count > 0 && dsStatus.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in dsStatus.Tables[0].Rows)
                        {
                            string flagName = Convert.ToString(row[FlagTypeName]);
                            if (flagName == MobileAccountFlag)
                            {
                                flagTypeId = Convert.ToInt32(row[FlagTypeId]);
                                break;
                            }
                        }
                    }
                    var data = playerStatusFlagsDAL.GetPlayerFlagsDetail(playerId, flagTypeId, false);
                    if (data != null && data.Any() && data.FirstOrDefault().FlagDetail != null && data.FirstOrDefault().FlagDetail.Any() && data.FirstOrDefault().FlagDetail.FirstOrDefault().FlagDetail != null)
                    {
                        DateTimeOffset flagDto = data.FirstOrDefault().FlagDetail[0].FlagDetail.AccountDTO;
                        TimeZoneInfo localZone = null;
                        DateTime clientDateTime = DateTime.Now;
                        if (base.Session["TimeZone"] != null)
                        {
                            localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                        }
                        if (localZone != null)
                        {
                            clientDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(flagDto.UtcDateTime), localZone);
                        }
                        else
                        {
                            clientDateTime = flagDto.UtcDateTime.ToLocalTime();
                        }
                        txtActivationDate.Text = clientDateTime.ToString();
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
        }
    }
}