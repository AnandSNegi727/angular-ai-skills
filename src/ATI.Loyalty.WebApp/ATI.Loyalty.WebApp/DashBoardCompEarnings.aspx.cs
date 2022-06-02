using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Configuration;
using ATI.Loyalty.Common.Utility.Utilities;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardCompEarnings : System.Web.UI.Page
    {
        const string ClassRed = "(CLASSRED)";
        GroupPermissionInfo _objGroupPermission;

        #region "Events"
        protected void whdgCompEarnings_InitializeBand(object sender, BandEventArgs e)
        {
            BoundDataField headercolumn;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (_objGroupPermission.VIEWEARNINGDETAIL)
            {
                if (e.Band.Key == "TransDate")
                {
                    headercolumn = (BoundDataField)e.Band.Columns.FromKey("FlexRuleName");
                    headercolumn.Hidden = false;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Cache.Remove("CompEarning");
            }

            if (Session["PlayerId"] != null)
            {
                int PlayerId = Convert.ToInt32(Session["PlayerId"]);
                BindDataGrid(PlayerId);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
        }
        #endregion

        #region User Define Function
        private void BindDataGrid(int iPlayerId)
        {
            try
            {
                DataSet dsTierDetails = new DataSet();
                DashBoardCompEarningsManager objDashBoardCompEarningsManager = new DashBoardCompEarningsManager();
                dsTierDetails = objDashBoardCompEarningsManager.GetDashBoardCompEarningsPlayerWise(iPlayerId);
                DataRelation dRelation = new DataRelation("TransactionDate", dsTierDetails.Tables[0].Columns["TransactionDate"], dsTierDetails.Tables[1].Columns["TransactionDate"]);
                dsTierDetails.Relations.Add(dRelation);
                dsTierDetails.Tables[0].PrimaryKey = new DataColumn[] { dsTierDetails.Tables[0].Columns["Rowid"] };
                DataSet ds = ModifyExpiredResult(dsTierDetails);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    whdgCompEarnings.DataSource = ds;
                    whdgCompEarnings.DataBind();
                    MessageLabel.Visible = false;
                    MessageLabel.Text = string.Empty;
                }
                else
                {
                    MessageLabel.Visible = true;
                    MessageLabel.Text = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Visible = true;
                MessageLabel.Text = "No Data Found";
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashBoardCompEarnings", ex.Message);

            }
        }
        private DataSet ModifyExpiredResult(DataSet ds)
        {
            DataSet dsCompEarning = ds;
            //style='color:#BA0202;'
            string _FontColorRedPreTag = "";//<font style='color:#BA0202;'>";
            string _FontColorRedPostTag = "";// "</font>";

            dsCompEarning.Tables[0].Columns.Add("TransactionDateString", typeof(string));
            dsCompEarning.Tables[0].Columns.Add("EarnedString", typeof(string));
            dsCompEarning.Tables[1].Columns.Add("TransactionDateString", typeof(string));
            dsCompEarning.Tables[1].Columns.Add("EarnedString", typeof(string));

            String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

            for (int i = 0; i < dsCompEarning.Tables[0].Rows.Count; i++)
            {

                DataView DvComp = dsCompEarning.Tables[1].DefaultView;
                DvComp.RowFilter = "TransactionDate =  #" + Convert.ToDateTime(dsCompEarning.Tables[0].Rows[i]["TransactionDate"]).ToString("MM/dd/yyyy HH:mm:ss") + "#";
                int Expired = 0;
                for (int j = 0; j < DvComp.Count; j++)
                {
                    if (Convert.ToString(DvComp[j]["TransactionTypeName"]) == "Expiration")
                    {
                        Expired++;
                    }
                }

                // Format the Earned Comp Amount
                if (dsCompEarning.Tables[0].Rows[i]["Earned"] != DBNull.Value)
                {
                    long bucketTypeId = Convert.ToInt64(dsCompEarning.Tables[0].Rows[i]["BucketTypeId"]);
                    Decimal amount = Convert.ToDecimal(dsCompEarning.Tables[0].Rows[i]["Earned"]);
                    dsCompEarning.Tables[0].Rows[i]["Earned"] = NumberFormatterUtil.Format(amount, bucketTypeId, connString);
                }

                if (Expired > 0)
                {
                    if (dsCompEarning.Tables[0].Rows[i]["TransactionDate"] != DBNull.Value)
                    {
                        dsCompEarning.Tables[0].Rows[i]["TransactionDateString"] = ClassRed + _FontColorRedPreTag + Convert.ToDateTime(dsCompEarning.Tables[0].Rows[i]["TransactionDate"]).ToShortDateString() + _FontColorRedPostTag;
                    }
                    else dsCompEarning.Tables[0].Rows[i]["TransactionDateString"] = ClassRed;
                    dsCompEarning.Tables[0].Rows[i]["EarnedString"] = _FontColorRedPreTag + Convert.ToDecimal(dsCompEarning.Tables[0].Rows[i]["Earned"]).ToString("C") + _FontColorRedPostTag;
                }
                else
                {
                    if (dsCompEarning.Tables[0].Rows[i]["TransactionDate"] != DBNull.Value)
                    {
                        dsCompEarning.Tables[0].Rows[i]["TransactionDateString"] = Convert.ToDateTime(dsCompEarning.Tables[0].Rows[i]["TransactionDate"]).ToShortDateString();
                    }
                    dsCompEarning.Tables[0].Rows[i]["EarnedString"] = Convert.ToDecimal(dsCompEarning.Tables[0].Rows[i]["Earned"]).ToString("C"); 
                }
            }

            for (int i = 0; i < dsCompEarning.Tables[1].Rows.Count; i++)
            {
                // Format the Earned Comp Amount
                if (dsCompEarning.Tables[1].Rows[i]["Earned"] != DBNull.Value)
                {
                    long bucketTypeId = Convert.ToInt64(dsCompEarning.Tables[1].Rows[i]["BucketTypeId"]);
                    Decimal amount = Convert.ToDecimal(dsCompEarning.Tables[1].Rows[i]["Earned"]);
                    dsCompEarning.Tables[1].Rows[i]["Earned"] = NumberFormatterUtil.Format(amount, bucketTypeId, connString);
                }

                if (Convert.ToString(dsCompEarning.Tables[1].Rows[i]["TransactionTypeName"]) == "Expiration")
                {
                    if (dsCompEarning.Tables[1].Rows[i]["TransDate"] != DBNull.Value)
                    {
                        dsCompEarning.Tables[1].Rows[i]["TransactionDateString"] = ClassRed + _FontColorRedPreTag + Convert.ToDateTime(dsCompEarning.Tables[1].Rows[i]["TransDate"]).ToString() + _FontColorRedPostTag;
                    }
                    else
                        dsCompEarning.Tables[0].Rows[i]["TransactionDateString"] = ClassRed;
                    dsCompEarning.Tables[1].Rows[i]["TransactionTypeName"] = _FontColorRedPreTag + "EXPIRED" + _FontColorRedPostTag;
                    dsCompEarning.Tables[1].Rows[i]["EarnedString"] = _FontColorRedPreTag + Convert.ToDecimal(dsCompEarning.Tables[1].Rows[i]["Earned"]).ToString("C") + _FontColorRedPostTag;
                    dsCompEarning.Tables[1].Rows[i]["PropertyName"] = _FontColorRedPreTag + Convert.ToString(dsCompEarning.Tables[1].Rows[i]["PropertyName"]) + _FontColorRedPostTag;
                }
                else
                {
                    if (dsCompEarning.Tables[1].Rows[i]["TransDate"] != DBNull.Value)
                    {
                        dsCompEarning.Tables[1].Rows[i]["TransactionDateString"] = Convert.ToDateTime(dsCompEarning.Tables[1].Rows[i]["TransDate"]).ToString();
                    }

                    dsCompEarning.Tables[1].Rows[i]["EarnedString"] = Convert.ToDecimal(dsCompEarning.Tables[1].Rows[i]["Earned"]).ToString("C");
                }
            }


            return dsCompEarning;
        }

        protected void whdgCompEarnings_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            if (e.Row.Items[0].Text.ToUpper().Contains(ClassRed))
            {
                e.Row.CssClass = "red";
                e.Row.Items[0].Text = e.Row.Items[0].Text.Replace(ClassRed, "");
            }
        }


        #endregion

    }
}
