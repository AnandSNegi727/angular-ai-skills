using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class DiscretionaryCompMatrix : BasePage
    {

        #region PUBLIC DECLARATIONS
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        DisCompDAL dal = new DisCompDAL();
        ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
        TierConfigManager tierMgr = new TierConfigManager();
        List<ADTLevel> LookupADT = null;        
        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                //btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
                //btnAddProperty.Enabled = objGroupPermission.ADDPROPCONFIG && objGroupPermission.EDITPROPCONFIG; 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Configuration Property", ex.Message);
            }
        }

        #endregion

        #region Page Load
        protected void Page_Init(object sender, EventArgs e)
        {
            BindCalendar();
        }
        private void BindCalendar()
        {
            //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedFrom", Utility.addcalendar(txtFixedFromDate), true);
            //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedTo", Utility.addcalendar(txtFixedToDate), true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
               
                if (this.ValidatePageOnInitialization("MANAGEDISCRETIONARYCOMP", "MANAGE DISCRETIONARY COMP", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    setPermissions();
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        adsgroup = Convert.ToString(Session["ADGroupList"]);
                        sb = Convert.ToString(Session["LoginProperties"]);
                        UserSessionManager objUserSessionManager = new UserSessionManager();
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                        BindCompBasis();
                        BindCompMethod();

                        hidTabName.Value = Request["Tab"] ?? "Matrix";
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchProperty();
                        DisplayTab();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration Property", ex.Message);
            }
            lblMessage.Text = "";
        }


        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected string EvalADTName(string ADTLevelID)
        {
            if (LookupADT == null) LookupADT = dal.GetADTLevelList(null);
            return LookupADT.Find(x => x.ID == Convert.ToInt64(ADTLevelID)).Name;
        }

        //protected void BindCompParameter()
        //{
        //    List<CompParameter> stList = dal.GetCompParameterList(null);
        //    //ddlRatingType.DataSource = stList;
        //    //ddlRatingType.DataTextField = "Name";
        //    //ddlRatingType.DataValueField = "ID";
        //    //ddlRatingType.DataBind();

        //    //stList.Insert(0, new LookupInfo() { ID = 0, Name = "All" });
        //    //ddlRatingTypeFilter.DataSource = stList;
        //    //ddlRatingTypeFilter.DataTextField = "Name";
        //    //ddlRatingTypeFilter.DataValueField = "ID";
        //    //ddlRatingTypeFilter.DataBind();
        //}
        protected void BindCompBasis()
        {
            List<LookupInfo> stList = dal.GetCompBasisList();
            ddlCompBasis.DataSource = stList;
            ddlCompBasis.DataTextField = "Name";
            ddlCompBasis.DataValueField = "ID";
            ddlCompBasis.DataBind();
            //ddlAccrualBasis.DataSource = stList;
            //ddlAccrualBasis.DataTextField = "Name";
            //ddlAccrualBasis.DataValueField = "ID";
            //ddlAccrualBasis.DataBind();
        }
        protected void BindCompMethod()
        {
            List<LookupInfo> stList = dal.GetCompMethodList();
            ddlCompMethod.DataSource = stList;
            ddlCompMethod.DataTextField = "Name";
            ddlCompMethod.DataValueField = "ID";
            ddlCompMethod.DataBind();
            //ddlAccrualBucket.DataSource = stList;
            //ddlAccrualBucket.DataTextField = "Name";
            //ddlAccrualBucket.DataValueField = "ID";
            //ddlAccrualBucket.DataBind();

            //stList.Insert(0, new LookupInfo() { ID = 0, Name = "All" });
            //ddlAccrualBucketFilter.DataSource = stList;
            //ddlAccrualBucketFilter.DataTextField = "Name";
            //ddlAccrualBucketFilter.DataValueField = "ID";
            //ddlAccrualBucketFilter.DataBind();
        }
        #endregion

        #region Display
        private void DisplayProperty(long PropertyID)
        {
            ResetProperty();
            DataSet dsProperty = new DataSet();
            dsProperty = objConfigurationPropertyManager.getConfigurationPropertyDetails(PropertyID);
            hidID.Value = PropertyID.ToString();

            #region Fillin Data in Matrix Screen
            txtProperty.Text = dsProperty.Tables[0].Rows[0]["PropertyName"].ToString();
            chkUseDiscretionaryComp.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["DiscComp"]);
            chkUseDiscretionaryComp.Enabled = false;
            chkConfigureByTier.Checked = Convert.ToBoolean(dsProperty.Tables[0].Rows[0]["DiscCompByTier"] == DBNull.Value ? false : dsProperty.Tables[0].Rows[0]["DiscCompByTier"]);
            chkConfigureByTier.Enabled = false;

            btnManageTier.Visible = chkConfigureByTier.Checked;
            LVComp.DataSource = dal.GetCompMatrixListByProperty(PropertyID, null);
            LVComp.DataBind();
            #endregion

            #region Fill in Data in Configuration Screen
            CompParameter one = dal.GetCompParameterForProperty(PropertyID);
            hidCompParameterID.Value = one.ID.ToString();
            ddlCompBasis.SelectedValue = one.CompBasisID.ToString();
            ddlCompMethod.SelectedValue = one.CompMethodID.ToString();
            //ListItem basisItem = ddlCompBasis.Items.FindByValue(one.CompBasisID.ToString());
            //ListItem methodItem = ddlCompMethod.Items.FindByValue(one.CompMethodID.ToString());
            //int basisIndex = ddlCompBasis.Items.IndexOf(basisItem);
            //int methodIndex = ddlCompMethod.Items.IndexOf(methodItem);
            //ddlCompBasis.SelectedIndex = basisIndex;
            //ddlCompMethod.SelectedIndex = methodIndex;

            txtConsiderQuantity.Text = one.ConsiderQty.ToString();
            txtBasisQuantity.Text = one.BasisQty.ToString();
            #endregion

            txtDiscretionaryCompMethod.Text = ddlCompMethod.SelectedItem.ToString();
            //txtPropertyName.Text = one.Name;
            //txtMatrixName1.Text = one.Name;
            //txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", one.FromDate);
            //txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", one.FromDate);
            //txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}", one.ToDate);
            //txtFixedToTime.Text = string.Format("{0:hh:mm tt}", one.ToDate);
            //ddlRatingType.SelectedValue = one.RatingTypeID.ToString();
            //ddlAccrualBucket.SelectedValue = one.AccrualBucketID.ToString();
            //ddlAccrualBasis.SelectedValue = one.AccrualBasisTypeID.ToString();
            //txtTrips.Text = one.Trips.ToString();
            //txtMonths.Text = one.Months.ToString();
            //Utility.DisplayTime(txtFixedFromTime);
            //Utility.DisplayTime(txtFixedToTime);
            //chkActive.Checked = one.Active;
            btnDeleteProperty.Visible = false;
        }


        private void ResetProperty()
        {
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

        private void SearchProperty()
        {
            DataSet dsProperty = new DataSet();
            DataSet dsFilteredProperty = new DataSet();
            DataTable dtFilteredTable = new DataTable();

            DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
            dtFilteredTable.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("PropertyTypeDesc", typeof(string));
            dtFilteredTable.Columns.Add(dc2);

            try
            {
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sb, _GlobalPrivillage);

                DataRow row;
                string sqlwhere = "";
                btnActive.CssClass = "LINKOFF";
                btnInactive.CssClass = "LINKOFF";
                btnAll.CssClass = "LINKOFF";
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value.ToString()))
                {
                    case ActiveFilter.Active:
                        sqlwhere = "Active=1";
                        btnActive.CssClass = "LINKON";
                        break;
                    case ActiveFilter.Inactive:
                        sqlwhere = "Active=0";
                        btnInactive.CssClass = "LINKON";
                        break;
                    case ActiveFilter.All:
                        sqlwhere = "";
                        btnAll.CssClass = "LINKON";
                        break;
                }

                foreach (DataRow dr in dsProperty.Tables[0].Select(sqlwhere))
                {
                    //adding rows that contain filter to new datarow which gets added to new datable which gets added to new dataset
                    if (dr["PropertyName"].ToString().ToLower().Contains(txtFilter.Text.ToLower()))
                    {
                        row = dtFilteredTable.NewRow();
                        row["PropertyID"] = Convert.ToInt64(dr["PropertyID"].ToString());
                        row["PropertyTypeDesc"] = dr["PropertyName"].ToString();
                        dtFilteredTable.Rows.Add(row);
                    }
                }

                dsFilteredProperty.Tables.Add(dtFilteredTable);

                lstProperty.DataSource = dsFilteredProperty;
                lstProperty.DataTextField = "PropertyTypeDesc";
                lstProperty.DataValueField = "PropertyID";
                lstProperty.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "PropertyVerticalSlice", ex.Message);

            }
            finally
            {
                dsProperty = null;
                dsFilteredProperty = null;
            }

            //dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sb, _GlobalPrivillage);
            //lstProperty.DataSource = dsProperty;
            //lstProperty.DataTextField = "PropertyName";
            //lstProperty.DataValueField = "PropertyID";
            //lstProperty.DataBind();
            ResetProperty();
            btnSave.Visible = false;
        }




        #endregion

        #region Saving & Validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = $"{Msg} {Localize("IsRequired")}";
                one.Focus();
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
            if (!int.TryParse(one.Text, out tmp) || tmp < 0)
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidZipCode(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
                return true;
            }
            else if (one.Text.Length != 5)
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}. {Localize("ZipCodeLength")}";
                one.Focus();
                return true;
            }
            else
            {
                if (tmp <= 0)
                {
                    lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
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
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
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
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}. {Localize("CompExchangeLevelLength")}";
                one.Focus();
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
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}. {Localize("DiscCompMethodLength")}";
                one.Focus();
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
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}. {Localize("PropCodeLength")}";
                one.Focus();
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
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}. {Localize("CorpPropIdLength")}";
                one.Focus();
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
            if (!Decimal.TryParse(one.Text, out tmp) || tmp < 0)
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidDecimalC(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp) || tmp <= 0)
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsValidDateTime(TextBox one, string Msg)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg} {Localize("IsInvalid")}";
                one.Focus();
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
                lblMessage.Text = $"{Msg} {Localize("PleaseSelect")}";
                ddl.Focus();
                return true;
            }

            return false;

        }
        private bool ValidProperty()
        {
            // Manage Matrix Validation
            foreach (ListViewDataItem x in LVComp.Items)
            {
                Label l = (Label)x.FindControl("lblTierName");
                string ADTRange = l.Text;

                TextBox txtBox;
                txtBox = ((TextBox)x.FindControl("txtSlotTheoPCT"));
                if (IsRequired(txtBox, $"{Localize("SlotTheoPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("SlotTheoPercentageforADTRange")} {ADTRange}")) return false;

                txtBox = ((TextBox)x.FindControl("txtTableTheoPCT"));
                if (IsRequired(txtBox, $"{Localize("TableTheoPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("TableTheoPercentageforADTRange")} {ADTRange}")) return false;

                txtBox = ((TextBox)x.FindControl("txtOtherTheoPCT"));
                if (IsRequired(txtBox, $"{Localize("OtherTheoPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("OtherTheoPercentageforADTRange")} {ADTRange}")) return false;

                txtBox = ((TextBox)x.FindControl("txtSlotActPCT"));
                if (IsRequired(txtBox, $"{Localize("SlotActPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("SlotActPercentageforADTRange")} {ADTRange}")) return false;

                txtBox = ((TextBox)x.FindControl("txtTableActPCT"));
                if (IsRequired(txtBox, $"{Localize("TableActPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("TableActPercentageforADTRange")} {ADTRange}")) return false;

                txtBox = ((TextBox)x.FindControl("txtOtherActPCT"));
                if (IsRequired(txtBox, $"{Localize("OtherActPercentageforADTRange")} {ADTRange}")) return false;
                if (IsInvalidDecimal(txtBox, $"{Localize("OtherActPercentageforADTRange")} {ADTRange}")) return false;
            }

            // Manage Configuration Validation
            if (ddlCompBasis.SelectedIndex == -1) return false;
            if (ddlCompMethod.SelectedIndex == -1) return false;
            if (IsRequired(txtConsiderQuantity, Localize("ConsiderQuantity"))) return false;
            if (IsInvalidDecimalC(txtConsiderQuantity, Localize("ConsiderQuantity"))) return false;
            if (IsRequired(txtBasisQuantity, Localize("BasisQuantity"))) return false;
            if (IsInvalidDecimalC(txtBasisQuantity, Localize("BasisQuantity"))) return false;

            //if (IsRequired(txtPropertyName, "Property Name")) return false;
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
            if (ValidProperty())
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

                CompParameter one2 = new CompParameter();
                one2.ID = Convert.ToInt64(hidCompParameterID.Value);
                one2.PropertyID = Convert.ToInt64(hidID.Value);
                one2.CompBasisID = Convert.ToInt64(ddlCompBasis.SelectedValue);
                one2.CompMethodID = Convert.ToInt64(ddlCompMethod.SelectedValue);
                one2.ConsiderQty = Convert.ToInt32(txtConsiderQuantity.Text);
                one2.BasisQty = Convert.ToInt32(txtBasisQuantity.Text);
                one2.Active = true;
                one2.UpdatedBy = objSessionInfo.LoginName;
                one2 = dal.SaveCompParameter(one2);

                SearchProperty();
                lblMessage.Text = Localize("CompMatrixUpdated");

                lstProperty.SelectedValue = hidID.Value;
                lstProperty_SelectedIndexChanged(null, null);



                //bool result = dal.SaveProperty(one, list, one2, _addedLocationList, _removedLocationList);
                //SearchProperty();
                //if (result)
                //{
                //    lblMessage.Text = "Bucket View Exception Updated";
                //}
                //else
                //{
                //    lblMessage.Text = "Failed to save Bucket View Exception";
                //}

                // Saving Location
                /*if (chkLocationActive.Checked)
                {
                    foreach (PropertyProperty one3 in _addedLocationList)
                    {
                        dal.SavePropertyProperty(new PropertyProperty()
                        {
                            ID = one3.ID,
                            Name = one3.Name,
                            PropertyID = one3.PropertyID,
                            PropertyID = Convert.ToInt64(hidID.Value),
                            PropertyPropertyID = one3.ID
                        });
                    }
                    foreach (PropertyProperty one3 in _removedLocationList)
                    {
                        dal.DeletePropertyProperty(new PropertyProperty()
                        {
                            ID = one3.ID,
                            Name = one3.Name,
                            PropertyID = one3.PropertyID,
                            PropertyID = Convert.ToInt64(hidID.Value),
                            PropertyPropertyID = one3.ID
                        });
                    }
                }*/

                // Select Last Selected one
                //if (one.ID != -1 && one.Active)
                //{
                //    lstProperty.SelectedValue = one.ID.ToString();
                //    lstProperty_SelectedIndexChanged(null, null);
                //}
                //else
                //{
                //    lstProperty.SelectedIndex = -1;
                //    ResetProperty();
                //}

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
            SearchProperty();
        }
        protected void lstProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayProperty(Convert.ToInt64(lstProperty.SelectedValue));
            btnSave.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstProperty.SelectedIndex = -1;
            ResetProperty();
            hidID.Value = "-1";
            hidTabName.Value = "Exception";
            DisplayTab();
            btnSave.Visible = false;
        }
        protected void btnDeleteProperty_Click(object sender, ImageClickEventArgs e)
        {
            lblMessage.Text = Localize("PropertyMarkedForDeletion");
            btnSave.Visible = true;
        }
        #endregion

        #region TABS
        protected void btnConfiguration_Click(object sender, EventArgs e)
        {
            hidTabName.Value = "Configuration";
            DisplayTab();
        }
        protected void btnMatrix_Click(object sender, EventArgs e)
        {
            hidTabName.Value = "Matrix";
            DisplayTab();
        }

        private void DisplayTab()
        {
            pnlConfiguration.Visible = false;
            pnlMatrix.Visible = false;
            //if (btnConfiguration.CssClass.Contains("btn-primary"))
            //    btnConfiguration.AddCssClass("btn-primary");
            //if (btnMatrix.CssClass.Contains("btn-primary"))
            //    btnMatrix.AddCssClass("btn-primary");
            //if (btnManageADTRanges.CssClass.Contains("btn-primary"))
            //    btnManageADTRanges.AddCssClass("btn-primary");

            switch (hidTabName.Value)
            {
                case "Configuration":
                    pnlConfiguration.Visible = true;
                    btnConfiguration.RemoveCssClass("btn-secondary");
                    btnConfiguration.AddCssClass("btn-primary");
                    btnMatrix.RemoveCssClass("btn-primary");
                    btnMatrix.AddCssClass("btn-secondary");

                    break;
                case "Matrix":
                    pnlMatrix.Visible = true;
                    btnMatrix.RemoveCssClass("btn-secondary");
                    btnMatrix.AddCssClass("btn-primary");
                    btnConfiguration.RemoveCssClass("btn-primary");
                    btnConfiguration.AddCssClass("btn-secondary");

                    break;
            }
        }
        #endregion


        protected void btnProperty_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ConfigProperty.aspx");
        }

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

        protected void ddlRatingTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void ddlAccrualBucketFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void btnManageADTRanges_Click(object sender, EventArgs e)
        {
            Response.Redirect("DiscretionaryComp.aspx");
        }

        protected void ucMatrixTier_Closed(object sender, EventArgs e)
        {
            ucDiscretionartyCompMatrixTier1.HideLVComp();
            wdwTier.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnManageTier_Click(object sender, EventArgs e)
        {
            ucDiscretionartyCompMatrixTier1.PropertyID = Convert.ToInt64(hidID.Value);
            ucDiscretionartyCompMatrixTier1.HideLVComp();
            wdwTier.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }


    }
}