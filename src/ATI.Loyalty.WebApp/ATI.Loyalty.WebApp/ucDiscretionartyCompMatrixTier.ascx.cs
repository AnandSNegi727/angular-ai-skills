using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using BUSINESS.Manager;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class ucDiscretionartyCompMatrixTier : System.Web.UI.UserControl
    {

        #region PUBLIC DECLARATIONS
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        DisCompDAL dal = new DisCompDAL();
        TierConfigManager tierMgr = new TierConfigManager();
        List<ADTLevel> LookupADT = null;
        public long PropertyID {
            set { hidPropertyID.Value = value.ToString(); }
            get { return Convert.ToInt64(hidPropertyID.Value); }
        }
        public event EventHandler Closed;
        #endregion

        #region Page Load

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

                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    SearchTier();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration Tier", ex.Message);
            }
            lblMessage.Text = "";
        }

        protected string EvalADTName(string ADTLevelID)
        {
            if (LookupADT == null) LookupADT = dal.GetADTLevelList(null);
            return LookupADT.Find(x => x.ID == Convert.ToInt64(ADTLevelID)).Name;
        }

        #endregion

        #region Display
        private void DisplayTier(long TierID)
        {
            ResetTier();
            LVComp.Visible = true;
            hidID.Value = TierID.ToString();

            #region Fillin Data in Matrix Screen
            LVComp.DataSource = dal.GetCompMatrixListByProperty(PropertyID,TierID );
            LVComp.DataBind();
            #endregion

        }


        private void ResetTier()
        {
            LVComp.Visible = false;
            //hidID.Value = "-1";
            //txtPropertyName.Text = "";
            //txtMatrixName1.Text = txtPropertyName.Text;
            //txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
            //txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date.Add(new TimeSpan(0)));
            //txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}",DateTime.Now.AddMonths(1));
            //txtFixedToTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date.AddHours(12));
            //ddlRatingType.SelectedIndex = -1;
            //ddlAccrualBucket.SelectedIndex = -1;
            //ddlAccrualBasis.SelectedIndex = -1;
            //txtTrips.Text = "";
            //txtMonths.Text = "";
            //Utility.DisplayTime(txtFixedFromTime);
            //Utility.DisplayTime(txtFixedToTime);
            //chkActive.Checked = false;
            //pnlTier.Visible = false;

        }
        //private void ResetCompMatrix(long PropertyID)
        //{
        //    List<CompMatrix> list = new List<CompMatrix>();
        //    foreach (CompMatrix one in dal.GetCompMatrixList(PropertyID))
        //    {
        //        list.Add(new CompMatrix()
        //        {
        //            ID = -1,
        //            PropertyID = -1, 
        //            ReinvestmentValue=0, 
        //            UpdatedBy=objSessionInfo.LoginName, 
        //            TheoWinRangeID=0,
        //            TierID = one.TierID,
        //            Active = true
        //        });
        //    }
        //    LVTier.DataSource = list;
        //    LVTier.DataBind();
        //}

        private void SearchTier()
        {
            DataSet dsTier = new DataSet();
            DataSet dsFilteredTier = new DataSet();
            DataTable dtFilteredTable = new DataTable();

            DataColumn dc1 = new DataColumn("TierID", typeof(long));
            dtFilteredTable.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("TierName", typeof(string));
            dtFilteredTable.Columns.Add(dc2);

            try
            {
                dsTier = tierMgr.GetTierConfigSliceDetals();;

                DataRow row;
                foreach (DataRow dr in dsTier.Tables[0].Rows)
                {
                    //adding rows that contain filter to new datarow which gets added to new datable which gets added to new dataset
                    if (dr["TierName"].ToString().ToLower().Contains(txtFilter.Text.ToLower()))
                    {
                        row = dtFilteredTable.NewRow();
                        row["TierID"] = Convert.ToInt64(dr["TierID"].ToString());
                        row["TierName"] = dr["TierName"].ToString() + "-" + dr["TierID"].ToString();
                        dtFilteredTable.Rows.Add(row);
                    }
                }

                dsFilteredTier.Tables.Add(dtFilteredTable);

                if (dsFilteredTier.Tables[0].Rows.Count > 0)
                {
                    lstTier.DataSource = dsFilteredTier;
                    lstTier.DataTextField = "TierName";
                    lstTier.DataValueField = "TierID";
                    lstTier.DataBind();
                }
                else
                {
                    lblMessage.Text = "Cannot find any tiers!";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "CompMatrixTier", ex.Message);

            }
            finally
            {
                dsTier = null;
                dsFilteredTier = null;
            }

            //dsTier = objConfigurationTierManager.getConfigurationTier(sb, _GlobalPrivillage);
            //lstTier.DataSource = dsTier;
            //lstTier.DataTextField = "TierName";
            //lstTier.DataValueField = "TierID";
            //lstTier.DataBind();
            ResetTier();
            btnCancel.Visible = false;
            btnSave.Visible = false;
        }




        #endregion

        #region Saving & Validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsInvalidZipCode(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else if (one.Text.Length != 5)
            {
                lblMessage.Text = Msg + " is invalid. Zip code should be 5 digits long";
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsInvalidOffset(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsInvalidCompExchangeLevel(TextBox one, string Msg)
        {
            if (one.Text.Length != 1)
            {
                lblMessage.Text = Msg + " is invalid. Comp Exchange Level should be 1 character long";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidDiscretionaryCompMethod(TextBox one, string Msg)
        {
            if (one.Text.Length != 1)
            {
                lblMessage.Text = Msg + " is invalid. Discretionary Comp Method should be 1 character long";
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsInvalidPropCode(TextBox one, string Msg)
        {
            if (one.Text.Length > 5)
            {
                lblMessage.Text = Msg + " is invalid. Prop code can only be max 5 characters long.";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidCorpPropID(TextBox one, string Msg)
        {
            if (one.Text.Length > 4)
            {
                lblMessage.Text = Msg + " is invalid. Corp Prop ID can only be max 4 characters long.";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidDecimal(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDateTime(TextBox one, string Msg)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidDropdownSelection(DropDownList ddl, string Msg)
        {
            if (Convert.ToInt32(ddl.SelectedValue.ToString()) < 1)
            {
                lblMessage.Text = Msg + " not selected. Please make a selection.";
                return true;
            }

            return false;

        }
        private bool ValidTier()
        {
            //if (IsRequired(txtTierName, "Tier Name")) return false;
            //if (IsValidDateTime(txtFixedFromDate, "From Date")) return false;
            //if (IsValidDateTime(txtFixedToDate, "To Date")) return false;
            //if (IsValidDateTime(txtFixedFromTime, "From Time")) return false;
            //if (IsValidDateTime(txtFixedToTime, "To Time")) return false;
            //if (CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text) >= CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text))
            //{
            //    lblMessage.Text = "From Datetime cannot be before To Datetime!";
            //    return false;
            //}
            //if (IsInvalidDropdownSelection(ddlRatingType, "Rating type")) return false;
            //if (IsInvalidDropdownSelection(ddlAccrualBucket, "Accrual Bucket")) return false;
            //if (IsInvalidDropdownSelection(ddlAccrualBasis, "Accrual Basis")) return false;
            //if (IsInvalidInt(txtTrips, "Trips")) return false;
            //if (IsInvalidInt(txtMonths, "Months")) return false;
            //foreach (ListViewDataItem x in LVTier.Items)
            //{
            //    if (IsInvalidDecimal(((TextBox)x.FindControl("txtReinvestmentValue")), "Reinvestment Value")) return false;
            //}
            return true;
        }
        private DateTime CombineDateAndTime(string Date, string Time)
        {
            DateTime date = Convert.ToDateTime(Date);
            DateTime time = Convert.ToDateTime(Time);
            return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidTier())
            {
                List<CompMatrix> list = new List<CompMatrix>();
                foreach (ListViewDataItem x in LVComp.Items)
                {
                    CompMatrix one1 = new CompMatrix();
                    one1.CompMatrixID = Convert.ToInt64(((Label)x.FindControl("lblID")).Text);
                    one1.ADTLevelID = Convert.ToInt64(((Label)x.FindControl("lblADTLevelID")).Text);
                    one1.RegionID = Convert.ToInt64(((Label)x.FindControl("lblRegionID")).Text);
                    one1.PropertyID = Convert.ToInt64(((Label)x.FindControl("lblPropertyID")).Text);
                    one1.TierID = Convert.ToInt64(((Label)x.FindControl("lblTierID")).Text);
                    one1.CompParameterID = Convert.ToInt64(((Label)x.FindControl("lblCompParameterID")).Text);
                    one1.SlotTheoPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtSlotTheoPCT")).Text);
                    one1.TableTheoPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtTableTheoPCT")).Text);
                    one1.OtherTheoPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtOtherTheoPCT")).Text);
                    one1.SlotActPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtSlotActPCT")).Text);
                    one1.TableActPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtTableActPCT")).Text);
                    one1.OtherActPCT = Convert.ToDecimal(((TextBox)x.FindControl("txtOtherActPCT")).Text);
                    one1.Active = true;
                    one1.UpdatedBy = objSessionInfo.LoginName;
                    list.Add(one1);
                }
                bool result = dal.SaveCompMatrixList(list);

                SearchTier();
                lblMessage.Text = "Comp Matrix Updated";

                lstTier.SelectedValue = hidID.Value;
                lstTier_SelectedIndexChanged(null, null);

            }

       
        }
        #endregion

        #region UI Event
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }
        private void ApplyListBoxFilter()
        {
            SearchTier();
        }
        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayTier(Convert.ToInt64(lstTier.SelectedValue));
            btnCancel.Visible = true;
            btnSave.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTier.SelectedIndex = -1;
            ResetTier();
            hidID.Value = "-1";
            btnCancel.Visible = false;
            btnSave.Visible = false;
        }

        public void HideLVComp()
        {
            lstTier.SelectedIndex = -1;
            ResetTier();
            hidID.Value = "-1";
            btnCancel.Visible = false;
            btnSave.Visible = false;
        }

        #endregion

        enum ActiveFilter { Active, Inactive, All }
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }
        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }
        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            Closed(this, EventArgs.Empty);
        }
    }
}