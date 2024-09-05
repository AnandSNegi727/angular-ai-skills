using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Rewards.DAL;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.DAL;
using BUSINESS.Manager;
using ATI.Loyalty.Doorman.Common;
using BUSINESS.Utitlity;
using System.Reflection;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigBaseReinvestment : BasePage
    {

        #region " Variable, Properties, View State, Enums "

        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _globalPrivillage;
        GroupPermissionInfo objGroupPermission;
        BaseReinvestmentDAL dal = new BaseReinvestmentDAL();
        ManageBaseReinvestmentDal manageDal = new ManageBaseReinvestmentDal();
        TierConfigManager tierMgr = new TierConfigManager();
        DataSet dsTier = null;
        private long _baseReinvestmentID;

        #region "Enums"
        enum ActiveFilter { Active, Inactive, All }

        #endregion

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        #endregion

        #region " SET PERMISSIONS "

        private void SetPermissions()
        {
            try
            {
                //btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
                //btnAddBaseReinvestment.Enabled = objGroupPermission.ADDPROPCONFIG && objGroupPermission.EDITPROPCONFIG; 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region " Page Events "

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

                adsgroup = Convert.ToString(Session["ADGroupList"]);
                sb = Convert.ToString(Session["LoginProperties"]);
                UserSessionManager objUserSessionManager = new UserSessionManager();
                _globalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);


                if (this.ValidatePageOnInitialization("EDITBASEREINVESTMENT", "Configure Base Reinvestment", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {

                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;


                        BindPropertyList();
                        BindRatingTypes();
                        BindAccrualBasisTypes();
                        GetAllGameCodes(true);

                        hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
                        SearchBaseReinvestment(Convert.ToInt64(ddlRatingTypeFilter.SelectedValue));
                        ResetBaseReinvestment();
                        DisplayTab();
                        EnableBaseInvestment(false);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(hidBaseReinvestmentID.Value))
                            _baseReinvestmentID = Convert.ToInt64(hidBaseReinvestmentID.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            lblMessage.Text = string.Empty;
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void ddlRatingTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchBaseReinvestment(Convert.ToInt64(ddlRatingTypeFilter.SelectedValue));
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetBaseReinvestment();
            EnableBaseInvestment(false);
            SearchBaseReinvestment(Convert.ToInt64(ddlRatingTypeFilter.SelectedValue));
        }

        protected void lstBaseReinvestment_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlConfiguration.Visible = true;
            pnlMatrix.Visible = false;
            DisplayBaseReinvestment(Convert.ToInt64(lstBaseReinvestment.SelectedValue));
            hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
            DisplayTab();
        }

        protected void btnAddBaseReinvestment_Click(object sender, EventArgs e)
        {
            hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
            DisplayTab();
            ResetBaseReinvestment();
            EnableBaseInvestment(true);
            GetAllGameCodes(true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
            DisplayTab();
            ResetBaseReinvestment();
            EnableBaseInvestment(false);
        }

        #endregion

        #region " Page level Common Methods "

        protected string EvalTierName(string TierID)
        {
            if (dsTier == null) dsTier = tierMgr.GetTierConfigSliceDetals();
            return dsTier.Tables[0].Select("TierID=" + TierID)[0]["TierName"].ToString();
        }

        protected void BindPropertyList()
        {
            List<LookupInfo> pList = manageDal.GetPropertyList();
            ddlProperty.DataSource = pList;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
        }

        protected void BindRatingTypes()
        {
            List<LookupInfo> stList = manageDal.GetRatingTypeList();
            // Rating type drop down
            ddlRatingType.DataSource = stList;
            ddlRatingType.DataTextField = "Name";
            ddlRatingType.DataValueField = "ID";
            ddlRatingType.DataBind();

            //Filter drop down
            stList.Insert(0, new LookupInfo() { ID = 0, Name = "All" });
            ddlRatingTypeFilter.DataSource = stList;
            ddlRatingTypeFilter.DataTextField = "Name";
            ddlRatingTypeFilter.DataValueField = "ID";
            ddlRatingTypeFilter.DataBind();
        }

        protected void BindAccrualBasisTypes()
        {
            List<LookupInfo> stList = manageDal.GetAccrualBasisTypeList();
            ddlAccrualBasis.DataSource = stList;
            ddlAccrualBasis.DataTextField = "Name";
            ddlAccrualBasis.DataValueField = "ID";
            ddlAccrualBasis.DataBind();
        }

        private void DisplayTab()
        {
            pnlConfiguration.Visible = false;
            pnlMatrix.Visible = false;

            switch (hidTabName.Value)
            {
                case "Configuration":
                    pnlConfiguration.Visible = true;
                    btnMatrixSave.Visible = false;
                    btnSave.Visible = true;
                    btnMatrix.RemoveCssClass("active");
                    btnConfiguration.AddCssClass("active");
                    break;
                case "Matrix":
                    if (!string.IsNullOrEmpty(hidID.Value))
                    {
                        pnlMatrix.Visible = true;
                        btnConfiguration.RemoveCssClass("active");
                        btnMatrix.AddCssClass("active");
                        btnMatrixSave.Visible = true;
                        btnSave.Visible = false;
                        DisplayBaseReinvestmentMatrix(Convert.ToInt64(hidID.Value));
                    }
                    else
                    {
                        hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
                        pnlConfiguration.Visible = true;
                        pnlMatrix.Visible = false;
                        btnMatrix.RemoveCssClass("active");
                        btnConfiguration.AddCssClass("active");
                    }
                    break;
            }
        }

        private void ResetBaseReinvestment()
        {
            hidID.Value = string.Empty;
            txtBaseReinvestmentName.Text = string.Empty;
            txtMatrixName1.Text = txtBaseReinvestmentName.Text.Trim();
            txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now);
            txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", DateTime.Now.Date.Add(new TimeSpan(0)));
            txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}", DateTime.Now.AddMonths(1));
            txtFixedToTime.Text = string.Format("{0:hh:mm tt}", (string)GetLocalResourceObject("ToTime"));
            txtFilter.Text = string.Empty;
            txtFilter1.Text = string.Empty;
            txtFilter2.Text = string.Empty;
            ddlProperty.SelectedIndex = -1;
            ddlRatingType.SelectedIndex = -1;
            ddlAccrualBasis.SelectedIndex = -1;
            txtTrips.Text = string.Empty;
            txtMonths.Text = string.Empty;
            lstSelected.Items.Clear();
            lstUnselected.Items.Clear();
            btnMatrixSave.Visible = false;
        }

        private void EnableBaseInvestment(bool IsEnable)
        {
            chkActive.Checked = IsEnable;
            pnlTier.Visible = IsEnable;
            pnlConfiguration.Enabled = IsEnable;
            btnSave.Visible = IsEnable;
            ShareBucketIsEnable(IsEnable);
        }

        private void ShareBucketIsEnable(bool isEnable)
        {
            btnSelect.Enabled = isEnable;
            btnSelectAll.Enabled = isEnable;
            btnDeselect.Enabled = isEnable;
            btnDeselectAll.Enabled = isEnable;
            if (isEnable)
            {
                btnSelect.RemoveCssClass("disabled");
                btnSelectAll.RemoveCssClass("disabled");
                btnDeselect.RemoveCssClass("disabled");
                btnDeselectAll.RemoveCssClass("disabled");
            }
            else
            {
                btnSelect.AddCssClass("disabled btn h-auto w-auto");
                btnSelectAll.AddCssClass("disabled btn h-auto w-auto");
                btnDeselect.AddCssClass("disabled btn h-auto w-auto");
                btnDeselectAll.AddCssClass("disabled btn h-auto w-auto");
            }
        }

        #endregion

        #region " Get BaseReinvestment /GamesCode / Display Data / Matrix Data "
        private void DisplayBaseReinvestment(long BaseReinvestmentID)
        {
            try
            {
                ResetBaseReinvestment();
                EnableBaseInvestment(true);

                List<BaseReinvestment> lstBaseReinstmnt = new List<BaseReinvestment>();
                DataSet dataSet = manageDal.GetAllManageBaseConfiguration(BaseReinvestmentID);
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    lstBaseReinstmnt = ConversionHelper.ConvertDataTableToList<BaseReinvestment>(dataSet.Tables[0]);
                }
                lstBaseReinstmnt.ForEach(bid =>
                {
                    hidID.Value = bid.ID.ToString();
                    txtMatrixName1.Text = bid.Name;
                    chkActive.Checked = bid.Active;
                    txtBaseReinvestmentName.Text = hidSelectedListName.Value = bid.Name;
                    txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", bid.FromDate);
                    txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", bid.FromDate);
                    txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}", bid.ToDate);
                    txtFixedToTime.Text = string.Format("{0:hh:mm tt}", bid.ToDate);
                    if (bid.PropertyID != 0) ddlProperty.SelectedValue = bid.PropertyID.ToString();
                    ddlRatingType.SelectedValue = bid.RatingTypeID.ToString();
                    ddlAccrualBasis.SelectedValue = bid.AccrualBasisTypeID.ToString();
                    txtTrips.Text = bid.Trips.ToString();
                    txtMonths.Text = bid.Months.ToString();
                });

                //Bind Selected Games Codes
                GetAllGameCodes(false, Convert.ToInt64(hidID.Value));
                //Bind UnSelected Games Codes
                GetAllGameCodes(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void DisplayBaseReinvestmentMatrix(long BaseReinvestmentID)
        {
            if (dsTier == null) dsTier = tierMgr.GetTierConfigSliceDetals();
            DataView dataView = dsTier.Tables[0].DefaultView;
            dataView.Sort = dsTier.Tables[0].Columns[8].ColumnName.ToString();
            DataTable sortedTable = dataView.ToTable();
            LVColHeader.DataSource = sortedTable;
            LVColHeader.DataBind();

            LVRowHeader.DataSource = manageDal.GetTheoWinRangeList(null);
            LVRowHeader.DataBind();

            LVTier.DataSource = manageDal.GetBaseReinvestmentMatrixList(BaseReinvestmentID);
            LVTier.GroupItemCount = sortedTable.Rows.Count;
            LVTier.DataBind();
        }

        private void SearchBaseReinvestment(long ratingType = 0)
        {
            try
            {
                List<BaseReinvestment> lstBaseReinstmnt = new List<BaseReinvestment>();
                DataSet dataSet = manageDal.GetAllManageBaseConfiguration();
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    lstBaseReinstmnt = ConversionHelper.ConvertDataTableToList<BaseReinvestment>(dataSet.Tables[0]);
                }
                if (!ratingType.Equals(0))
                {
                    lstBaseReinstmnt = lstBaseReinstmnt.FindAll(rd => rd.RatingTypeID == ratingType);
                }

                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        lstBaseReinstmnt = lstBaseReinstmnt.Where(x => x.Active).ToList();
                        break;
                    case ActiveFilter.Inactive:
                        lstBaseReinstmnt = lstBaseReinstmnt.Where(x => !x.Active).ToList();
                        break;
                }
                lstBaseReinvestment.DataSource = lstBaseReinstmnt.OrderBy(od => od.Name).ToList();
                lstBaseReinvestment.DataTextField = "Name";
                lstBaseReinvestment.DataValueField = "ID";
                lstBaseReinvestment.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem list in lstBaseReinvestment.Items)
                {
                    list.Attributes.Add("title", list.Text);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        private void GetAllGameCodes(bool IsAll, long? BaseTypeId = null)
        {

            try
            {
                List<BaseReinvestmentGameCode> lstGameCode = new List<BaseReinvestmentGameCode>();
                DataSet dataSet = manageDal.GetBaseReinvestmentGameCodeList(IsAll, BaseTypeId);
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    lstGameCode = ConversionHelper.ConvertDataTableToList<BaseReinvestmentGameCode>(dataSet.Tables[0]);
                }

                if (IsAll && BaseTypeId == null)
                {

                    //Remove Items from first list
                    if (lstSelected.Items.Count > 0)
                    {
                        foreach (ListItem item in lstSelected.Items)
                        {
                            lstGameCode.RemoveAll(x => x.ID == Convert.ToInt32(item.Value));
                        }
                    }

                    lstUnselected.DataSource = lstGameCode.OrderBy(x => x.GameCode).ToList();
                    lstUnselected.DataTextField = "GameCode";
                    lstUnselected.DataValueField = "ID";
                    lstUnselected.DataBind();

                    //Tooltip for all items of listbox
                    foreach (ListItem list in lstUnselected.Items)
                    {
                        list.Attributes.Add("title", list.Text);
                    }
                }
                else if (!IsAll && BaseTypeId != null)
                {
                    lstSelected.DataSource = lstGameCode.OrderBy(x => x.GameCode).ToList();
                    lstSelected.DataTextField = "GameCode";
                    lstSelected.DataValueField = "ID";
                    lstSelected.DataBind();

                    //Tooltip for all items of listbox
                    foreach (ListItem list in lstSelected.Items)
                    {
                        list.Attributes.Add("title", list.Text);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private DataTable GetSelectedGameCodes()
        {
            DataTable gameCodeDt = new DataTable();
            List<BaseReinvestmentGameCode> lstSlctGmeCd = new List<BaseReinvestmentGameCode>();
            if (lstSelected.Items.Count > 0)
            {
                foreach (ListItem item in lstSelected.Items)
                {
                    BaseReinvestmentGameCode gameCode = new BaseReinvestmentGameCode { ID = Convert.ToInt32(item.Value) };
                    lstSlctGmeCd.Add(gameCode);
                }
                gameCodeDt = ConversionHelper.ToDataTable(lstSlctGmeCd);
                DataColumnCollection columnCollection = gameCodeDt.Columns;
                if (columnCollection.Contains("GameCode"))
                {
                    columnCollection.Remove("GameCode");
                }
            }
            else
            {
                gameCodeDt = ConversionHelper.ToDataTable(lstSlctGmeCd);
                DataColumnCollection columnCollection = gameCodeDt.Columns;
                if (columnCollection.Contains("GameCode"))
                {
                    columnCollection.Remove("GameCode");
                }
            }
            return gameCodeDt;
        }

        #endregion

        #region " Validation and Save "

        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text.Trim() == "")
            {
                lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsgRequired");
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
            if (!int.TryParse(one.Text.Trim(), out tmp))
            {
                lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsgRequired");
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsgRequired");
                    return true;
                }
                return false;
            }
        }

        private bool IsInvalidDecimal(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text.Trim(), out tmp))
            {
                lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsg");
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsg");
                    return true;
                }
                return false;
            }
        }

        private bool IsValidDateTime(TextBox one, string Msg)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text.Trim(), out tmp))
            {
                lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsg");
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
                lblMessage.Text = Msg + (string)GetLocalResourceObject("ValidateMsg_Dropdown");
                return true;
            }

            return false;

        }

        private bool ValidateMatrixBaseValue()
        {
            foreach (ListViewDataItem x in LVTier.Items)
            {
                if (IsInvalidDecimal(((TextBox)x.FindControl("txtReinvestmentValue")), (string)GetLocalResourceObject("ValidateMsg_MatrixValue"))) return false;
            }
            return true;
        }

        private bool ValidBaseReinvestment()
        {
            if (IsRequired(txtBaseReinvestmentName, (string)GetLocalResourceObject("ValidateMsg_Name"))) return false;
            if (IsValidDateTime(txtFixedFromDate, (string)GetLocalResourceObject("ValidateMsg_FromDate"))) return false;
            if (IsValidDateTime(txtFixedToDate, (string)GetLocalResourceObject("ValidateMsg_ToDate"))) return false;
            if (IsValidDateTime(txtFixedFromTime, (string)GetLocalResourceObject("ValidateMsg_FromTime"))) return false;
            if (IsValidDateTime(txtFixedToTime, (string)GetLocalResourceObject("ValidateMsg_ToTime"))) return false;
            if (CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text) >= CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text))
            {
                lblMessage.Text = (string)GetLocalResourceObject("ValidateMsg_Date");
                return false;
            }
            if (IsInvalidDropdownSelection(ddlRatingType, (string)GetLocalResourceObject("ValidateMsg_Rating"))) return false;
            if (IsInvalidDropdownSelection(ddlAccrualBasis, (string)GetLocalResourceObject("ValidateMsg_Accrual"))) return false;
            if (IsInvalidInt(txtTrips, (string)GetLocalResourceObject("ValidateMsg_Trips"))) return false;
            if (IsInvalidInt(txtMonths, (string)GetLocalResourceObject("ValidateMsg_Months"))) return false;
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
            try
            {
                if (ValidBaseReinvestment())
                {
                    //Saving BaseReinvestment Table
                    BaseReinvestment baseRinvstObj = new BaseReinvestment()
                    {
                        ID = !string.IsNullOrEmpty(hidID.Value) ? Convert.ToInt64(hidID.Value) : -1,
                        Name = txtBaseReinvestmentName.Text.Trim(),
                        Active = chkActive.Checked,
                        FromDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text),
                        ToDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text),
                        PropertyID = Convert.ToInt64(ddlProperty.SelectedValue),
                        RatingTypeID = Convert.ToInt64(ddlRatingType.SelectedValue),
                        AccrualBasisTypeID = Convert.ToInt64(ddlAccrualBasis.SelectedValue),
                        Trips = Convert.ToInt32(txtTrips.Text),
                        Months = Convert.ToInt32(txtMonths.Text),
                    };

                    string baseTypeId;
                    long result = manageDal.ManageConfiguration_InsAndUpdate(baseRinvstObj, GetSelectedGameCodes(), SessionUserId, out baseTypeId);

                    if (result.Equals(-1))
                    {
                        SearchBaseReinvestment(Convert.ToInt64(ddlRatingTypeFilter.SelectedValue));
                        DisplayBaseReinvestment(Convert.ToInt64(baseTypeId));
                        hidID.Value = baseTypeId;
                        lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Config_StyleSetting");
                        lblMessage.Text = (string)GetLocalResourceObject("SuccessMsg_Config");
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else if(result.Equals(-100))
                    {
                        lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Config_StyleSetting");
                        lblMessage.Text = (string)GetLocalResourceObject("DuplicateMsg");
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Config_StyleSetting");
                        lblMessage.Text = (string)GetLocalResourceObject("ErrorMsg");
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Config_StyleSetting");
                lblMessage.Text = (string)GetLocalResourceObject("ErrorMsg");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnMatrixSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (ValidateMatrixBaseValue())
                {
                    List<BaseReinvestmentMatrix> lstMtrxDta = new List<BaseReinvestmentMatrix>();
                    foreach (ListViewDataItem x in LVTier.Items)
                    {
                        BaseReinvestmentMatrix baseReinvestment = new BaseReinvestmentMatrix
                        {
                            TheoWinRangeID = Convert.ToInt64(((Label)x.FindControl("lblTheoWinRangeID")).Text),
                            TierID = Convert.ToInt64(((Label)x.FindControl("lblTierID")).Text),
                            ReinvestmentValue = Convert.ToDecimal(((TextBox)x.FindControl("txtReinvestmentValue")).Text),
                            Active = true,
                        };
                        lstMtrxDta.Add(baseReinvestment);
                    }

                    DataTable matrixDt = ConversionHelper.ToDataTable(lstMtrxDta);
                    DataColumnCollection columnCollection = matrixDt.Columns;
                    columnCollection.Remove("ID");
                    columnCollection.Remove("BaseReinvestmentID");
                    columnCollection.Remove("UpdatedBy");
                    columnCollection.Remove("RowName");
                    columnCollection.Remove("ColName");

                    if (!string.IsNullOrEmpty(hidID.Value))
                    {
                        long result = manageDal.ManageMatrix_InsAndUpdate(Convert.ToInt64(hidID.Value), matrixDt, SessionUserId);

                        if (result.Equals(-1))
                        {
                            DisplayBaseReinvestmentMatrix(Convert.ToInt64(hidID.Value));
                            lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Matrix_StyleSetting");
                            lblMessage.Text = (string)GetLocalResourceObject("SuccessMsg_Matrix");
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Matrix_StyleSetting");
                            lblMessage.Text = (string)GetLocalResourceObject("ErrorMsg");
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Attributes["style"] = (string)GetLocalResourceObject("Matrix_StyleSetting");
                lblMessage.Text = (string)GetLocalResourceObject("ErrorMsg");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region " Tab Configuration / Matrix "
        protected void btnConfiguration_Click(object sender, EventArgs e)
        {
            hidTabName.Value = (string)GetLocalResourceObject("btn_TabConfig");
            DisplayTab();
        }

        protected void btnMatrix_Click(object sender, EventArgs e)
        {
            hidTabName.Value = (string)GetLocalResourceObject("btn_TabMatrix");
            DisplayTab();
        }

        #endregion

        #region " Game Code List box with Select/Deselect All "

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstUnselected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstUnselected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstSelected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstUnselected.Items.Remove(item);
                }
            }
        }

        protected void btnDeselect_Click(object sender, EventArgs e)
        {
            if (lstSelected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstSelected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstUnselected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstSelected.Items.Remove(item);
                }
            }
        }

        protected void btnSelectAll_Click(object sender, EventArgs e)
        {
            if (lstUnselected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstUnselected.Items)
                {
                    lstSelected.Items.Add(item);
                }
                lstUnselected.Items.Clear();
            }
        }

        protected void btnDeselectAll_Click(object sender, EventArgs e)
        {
            if (lstSelected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstSelected.Items)
                {
                    lstUnselected.Items.Add(item);
                }
                lstSelected.Items.Clear();
            }
        }

        #endregion

    }
}