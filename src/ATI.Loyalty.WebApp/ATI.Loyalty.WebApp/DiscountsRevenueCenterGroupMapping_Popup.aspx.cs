using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.LayoutControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DiscountsRevenueCenterGroupMapping_Popup : System.Web.UI.Page
    {
        #region Private Members
        GroupPermissionInfo _objGroupPermission;
        TerminalDiscountManager terminalDiscountManager = new TerminalDiscountManager();
        List<TerminalGroupDiscount> _locationList;
        public DropDownList ddlActiveDiscounts { get { return ddlActiveDiscount; } }
        SessionInfo _objGetSessionInfo;
        #endregion Private Members

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                }
                else
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                //Applying Permissions.
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                if (!_objGroupPermission.REVENUECENTERGROUPDISCMAPVIEW)
                {
                    maincontent.Visible = false;
                }
                if (!_objGroupPermission.REVENUECENTERGROUPDISCMAPEDIT)
                {
                    btnSave.Enabled = false;
                    btnSave.RemoveCssClass("CommandButton");
                    btnSave.AddCssClass("InactiveCommandButton");
                    btnSave.AddCssClass("RemoveButtonhover");
                }

                lblMessageGroup.Visible = false;
                wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
                if (!IsPostBack)
                {
                    BindProperty();
                    rblRevenueToDiscounts_CheckedChanged(null, null);
                    btnSave.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Terminal Groups", ex.Message);
            }
        }

        #endregion

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            OnPropertySelection();
        }

        /// <summary>
        /// Called when [property selection].
        /// </summary>
        private void OnPropertySelection()
        {
            long propertyID = 0;
            propertyID = long.TryParse(ddlProperty.SelectedValue, out propertyID) ? propertyID : 0;

            // clearing the existing ListBoxes.
            lstExcludeDiscount.Items.Clear();
            lstExcludedRevenueGroup.Items.Clear();
            lstIncludeDiscount.Items.Clear();
            lstIncludeRevenueGroup.Items.Clear();

            if (rblDiscountToRevenue.Checked)
            {
                //2nd Radio Button
                GetActiveDiscount_ByPropertyID(propertyID);
            }
            else
            {
                //1st Radio Button                
                GetRevenueGroup_ByPropertyID(propertyID);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlRevenueCenterGroup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlRevenueCenterGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetIncludedDiscounts();
            SetExcludedDiscounts();

            List<DiscountGroup> lstIncludedDiscounts;
            List<DiscountGroup> lstExcludedDiscounts;

            ListBoxToListDiscount(lstIncludeDiscount, out lstIncludedDiscounts);
            ListBoxToListDiscount(lstExcludeDiscount, out lstExcludedDiscounts);

            //Removing the Discounts from Excluded List which are already there in the Included List.
            foreach (DiscountGroup dg in lstIncludedDiscounts)
            {
                DiscountGroup exclude = lstExcludedDiscounts.Where(x => x.DiscountId == dg.DiscountId).FirstOrDefault();
                if (exclude != null)
                {
                    lstExcludedDiscounts.Remove(exclude);
                }
            }

            lstExcludeDiscount.Items.Clear();
            lstExcludeDiscount.DataSource = lstExcludedDiscounts;
            lstIncludeDiscount.DataTextField = "DiscountName";
            lstIncludeDiscount.DataValueField = "DiscountId";
            lstExcludeDiscount.DataBind();

            btnSave.Visible = true;
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlActiveDiscount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlActiveDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetIncludedRevenueGroup();
            SetExcludedRevenueGroup();

            List<TerminalGroupDiscount> lstIncludedRevGroup;
            List<TerminalGroupDiscount> lstExcludedRevGroup;

            ListBoxToListTerminalGroup(lstIncludeRevenueGroup, out lstIncludedRevGroup);
            ListBoxToListTerminalGroup(lstExcludedRevenueGroup, out lstExcludedRevGroup);

            //Removing the Discounts from Excluded List which are already there in the Included List.
            foreach (TerminalGroupDiscount dg in lstIncludedRevGroup)
            {
                TerminalGroupDiscount exclude = lstExcludedRevGroup.Where(x => x.TerminalGroupID == dg.TerminalGroupID).FirstOrDefault();
                if (exclude != null)
                {
                    lstExcludedRevGroup.Remove(exclude);
                }
            }

            lstExcludedRevenueGroup.Items.Clear();
            lstExcludedRevenueGroup.DataSource = lstExcludedRevGroup;
            lstExcludedRevenueGroup.DataTextField = "GroupName";
            lstExcludedRevenueGroup.DataValueField = "TerminalGroupID";
            lstExcludedRevenueGroup.DataBind();

            btnSave.Visible = true;
        }

        #region TerminalGroup Move In & Move Out

        #region AddRemove TerminalList
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "");
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "");
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "");
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "");
        }
        #endregion
        #endregion TerminalGroup Move In & Move Out

        #region SAVE & CANCEL

        /// <summary>
        /// Validates the record.
        /// </summary>
        /// <returns></returns>
        private bool ValidateRecord()
        {
            if (ddlProperty.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Property name is required.";
                return false;
            }
            if (ddlActiveDiscount.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Discount name is required.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validates the revenue.
        /// </summary>
        /// <returns></returns>
        private bool ValidateRevenue()
        {
            if (ddlProperty.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Property name is required.";
                return false;
            }
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Revenue Center Group is required.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Saves the record.
        /// </summary>

        private void SaveRecord()
        {
            try
            {
                string updatedBy = string.Empty;
                long successCode = 0;
                string successMessage = string.Empty;

                if (rblRevenueToDiscounts.Checked == true)
                {
                    long terminalGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);

                    List<DiscountGroup> lstIncludedDiscounts;
                    ListBoxToListDiscount(lstIncludeDiscount, out lstIncludedDiscounts);
                    string discountIDs = string.Join(", ", from item in lstIncludedDiscounts select item.DiscountId);
                    updatedBy = _objGetSessionInfo != null ? _objGetSessionInfo.LoginName : string.Empty;
                    TerminalDiscountManager.InsertDiscountTerminalGroups(terminalGroupID, discountIDs, updatedBy, out successCode, out successMessage);
                }
                else
                {
                    long discountID = Convert.ToInt64(ddlActiveDiscount.SelectedValue);

                    List<TerminalGroupDiscount> lstIncludedRevGroup;
                    ListBoxToListTerminalGroup(lstIncludeRevenueGroup, out lstIncludedRevGroup);
                    string terminalGroupIds = string.Join(", ", from item in lstIncludedRevGroup select item.TerminalGroupID);
                    updatedBy = _objGetSessionInfo != null ? _objGetSessionInfo.LoginName : string.Empty;
                    TerminalDiscountManager.InsertTerminalGroups(discountID, terminalGroupIds, updatedBy, out successCode, out successMessage);
                }

                lblMessageGroup.Text = successMessage;
                lblMessageGroup.Visible = true;
                lblMessageGroup.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveRecord", "Terminal Groups", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (rblRevenueToDiscounts.Checked == false)
            {
                if (ValidateRecord())
                    SaveRecord();
                else
                    lblMessageGroup.Visible = true;
            }
            else
            {
                if (ValidateRevenue())
                    SaveRecord();
                else
                    lblMessageGroup.Visible = true;
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);

        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetFormData();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        /// <summary>
        /// Resets the form data.
        /// </summary>
        private void ResetFormData()
        {
            ddlProperty.SelectedIndex = -1;
            ddlActiveDiscount.SelectedIndex = -1;
            ddlProperty.SelectedIndex = -1;
            ddlRevenueCenterGroup.SelectedIndex = -1;

            lstExcludeDiscount.Items.Clear();
            lstExcludedRevenueGroup.Items.Clear();
            lstIncludeDiscount.Items.Clear();
            lstIncludeRevenueGroup.Items.Clear();

            ddlActiveDiscount.Items.Clear();
            ddlRevenueCenterGroup.Items.Clear();

            lblMessageGroup.Visible = false;

            btnSave.Visible = true;
        }

        #endregion SAVE & CANCEL

        #region Private Methods

        private void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = TerminalDiscountManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();
            result.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
        }

        /// <summary>
        /// Gets the active discount_ by property identifier.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        private void GetActiveDiscount_ByPropertyID(long propertyId)
        {

            List<LookupInfo> Discounts = TerminalDiscountManager.GetActiveDiscountsByPropertyId(propertyId);
            Discounts = Discounts.Where(x => x.Active == true).ToList();

            Discounts.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlActiveDiscount.DataSource = Discounts;
            ddlActiveDiscount.DataTextField = "Name";
            ddlActiveDiscount.DataValueField = "ID";
            ddlActiveDiscount.DataBind();

        }

        #endregion  Private Methods

        #region RevenueCenterGroup

        /// <summary>
        /// Gets the revenue group_ by property identifier.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        private void GetRevenueGroup_ByPropertyID(long PropertyID)
        {

            _locationList = TerminalDiscountManager.GetTerminalGroupsByPropertyID(PropertyID);
            _locationList.Insert(0, new TerminalGroupDiscount() { TerminalGroupID = 0, GroupName = "Select" });
            ddlRevenueCenterGroup.DataSource = _locationList;
            ddlRevenueCenterGroup.DataTextField = "GroupName";
            ddlRevenueCenterGroup.DataValueField = "TerminalGroupID";
            ddlRevenueCenterGroup.DataBind();

        }

        /// <summary>
        /// Handles the CheckedChanged event of the rblRevenueToDiscounts control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void rblRevenueToDiscounts_CheckedChanged(object sender, EventArgs e)
        {
            rblDiscountToRevenue.Checked = false;
            pnlDiscountToRevenue.Visible = false;
            pnlRevenueToDiscounts.Visible = true;
            ddlProperty.SelectedIndex = -1;
            ddlActiveDiscount.SelectedIndex = -1;
            lstIncludeRevenueGroup.Items.Clear();
            lstExcludedRevenueGroup.Items.Clear();
            lblMessageGroup.Text = "";
            txtIncludeRevenueSearch.Text = "";
            txtNotIncludeRevenueSearch.Text = "";
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rblDiscountToRevenue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void rblDiscountToRevenue_CheckedChanged(object sender, EventArgs e)
        {
            rblRevenueToDiscounts.Checked = false;
            pnlRevenueToDiscounts.Visible = false;
            pnlDiscountToRevenue.Visible = true;
            ddlProperty.SelectedIndex = -1;
            ddlRevenueCenterGroup.SelectedIndex = -1;
            lstIncludeDiscount.Items.Clear();
            lstExcludeDiscount.Items.Clear();
            lblMessageGroup.Text = "";
            txtExcludeDiscountSearch.Text = "";
            txtIncludeDiscountSearch.Text = "";

        }

        /// <summary>
        /// Gets the excluded discounts.
        /// </summary>
        private void SetExcludedDiscounts()
        {
            long propertyID = 0;
            propertyID = long.TryParse(ddlProperty.SelectedValue, out propertyID) ? propertyID : 0;
            List<LookupInfo> discountTypeList;
            List<DiscountGroup> activeDiscounts = new List<DiscountGroup>();
            discountTypeList = TerminalDiscountManager.GetActiveDiscountsByPropertyId(propertyID);
            discountTypeList = discountTypeList.Where(x => x.Active == true).ToList();

            foreach (LookupInfo discount in discountTypeList)
            {
                activeDiscounts.Add(new DiscountGroup() { DiscountName = discount.Name, DiscountId = discount.ID });
            }
            lstExcludeDiscount.DataSource = activeDiscounts;
            lstExcludeDiscount.DataTextField = "DiscountName";
            lstExcludeDiscount.DataValueField = "DiscountId";
            lstExcludeDiscount.DataBind();
        }

        /// <summary>
        /// Gets the included discounts.
        /// </summary>
        private void SetIncludedDiscounts()
        {
            long terminalGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            long propertyID = Convert.ToInt64(ddlProperty.SelectedValue);

            List<DiscountGroup> discountList;
            discountList = TerminalDiscountManager.GetActiveDiscountGroupListData(terminalGroupID, propertyID);

            lstIncludeDiscount.DataSource = discountList;
            lstIncludeDiscount.DataTextField = "DiscountName";
            lstIncludeDiscount.DataValueField = "DiscountId";
            lstIncludeDiscount.DataBind();
        }

        /// <summary>
        /// Sets the excluded revenue group.
        /// </summary>
        private void SetExcludedRevenueGroup()
        {
            long propertyID = 0;
            propertyID = long.TryParse(ddlProperty.SelectedValue, out propertyID) ? propertyID : 0;

            List<TerminalGroupDiscount> terminalGroupList;
            terminalGroupList = TerminalDiscountManager.GetActiveTerminalGroupListData(propertyID);

            lstExcludedRevenueGroup.DataSource = terminalGroupList;
            lstExcludedRevenueGroup.DataTextField = "GroupName";
            lstExcludedRevenueGroup.DataValueField = "TerminalGroupID";
            lstExcludedRevenueGroup.DataBind();
        }

        /// <summary>
        /// Sets the included revenue group.
        /// </summary>
        private void SetIncludedRevenueGroup()
        {
            long discountID = Convert.ToInt64(ddlActiveDiscount.SelectedValue);
            long propertyID = Convert.ToInt64(ddlProperty.SelectedValue);

            List<TerminalGroupDiscount> lstIncludedTerminalGroup;
            lstIncludedTerminalGroup = TerminalDiscountManager.GetTerminalDiscountGroupsByID(propertyID, discountID);

            lstIncludeRevenueGroup.DataSource = lstIncludedTerminalGroup;
            lstIncludeRevenueGroup.DataTextField = "GroupName";
            lstIncludeRevenueGroup.DataValueField = "TerminalGroupID";
            lstIncludeRevenueGroup.DataBind();
        }

        /// <summary>
        /// ListBoxes to list discount.
        /// </summary>
        /// <param name="lstBox">The LST box.</param>
        /// <param name="lstOutput">The LST output.</param>
        private void ListBoxToListDiscount(ListBox lstBox, out List<DiscountGroup> lstOutput)
        {
            lstOutput = new List<DiscountGroup>();
            if (lstBox.Items.Count > 0)
            {
                foreach (ListItem item in lstBox.Items)
                {
                    long discountID = 0;
                    discountID = long.TryParse(item.Value, out discountID) ? discountID : 0;

                    DiscountGroup discount = new DiscountGroup();
                    discount.DiscountId = discountID;
                    discount.DiscountName = item.Text;
                    lstOutput.Add(discount);
                }
            }
        }

        /// <summary>
        /// ListBoxes to list terminal group.
        /// </summary>
        /// <param name="lstBox">The LST box.</param>
        /// <param name="lstOutput">The LST output.</param>
        private void ListBoxToListTerminalGroup(ListBox lstBox, out List<TerminalGroupDiscount> lstOutput)
        {
            lstOutput = new List<TerminalGroupDiscount>();
            if (lstBox.Items.Count > 0)
            {
                foreach (ListItem item in lstBox.Items)
                {
                    long terminalGroupID = 0;
                    terminalGroupID = long.TryParse(item.Value, out terminalGroupID) ? terminalGroupID : 0;

                    TerminalGroupDiscount terminalGroup = new TerminalGroupDiscount();
                    terminalGroup.TerminalGroupID = terminalGroupID;
                    terminalGroup.GroupName = item.Text;
                    lstOutput.Add(terminalGroup);
                }
            }
        }

        /// <summary>
        /// Moves the include items.
        /// </summary>
        /// <param name="isAdd">if set to <c>true</c> [is add].</param>
        /// <param name="panel">The panel.</param>
        private void MoveIncludeItems(bool isAdd, string panel)
        {
            try
            {
                if (panel == "Discount")
                {
                    if (isAdd)
                    {
                        for (int i = lstIncludeDiscount.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstIncludeDiscount.Items[i].Selected)
                            {
                                lstExcludeDiscount.Items.Add(lstIncludeDiscount.Items[i]);
                                lstExcludeDiscount.ClearSelection();
                                lstIncludeDiscount.Items.Remove(lstIncludeDiscount.Items[i]);
                            }
                        }
                    }

                    else
                    {
                        for (int i = lstExcludeDiscount.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstExcludeDiscount.Items[i].Selected)
                            {
                                lstIncludeDiscount.Items.Add(lstExcludeDiscount.Items[i]);
                                lstIncludeDiscount.ClearSelection();
                                lstExcludeDiscount.Items.Remove(lstExcludeDiscount.Items[i]);
                            }
                        }
                    }
                }
                else
                {
                    if (isAdd)
                    {
                        for (int i = lstIncludeRevenueGroup.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstIncludeRevenueGroup.Items[i].Selected)
                            {
                                lstExcludedRevenueGroup.Items.Add(lstIncludeRevenueGroup.Items[i]);
                                lstExcludedRevenueGroup.ClearSelection();
                                lstIncludeRevenueGroup.Items.Remove(lstIncludeRevenueGroup.Items[i]);
                            }
                        }
                    }
                    else
                    {
                        for (int i = lstExcludedRevenueGroup.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstExcludedRevenueGroup.Items[i].Selected)
                            {
                                lstIncludeRevenueGroup.Items.Add(lstExcludedRevenueGroup.Items[i]);
                                lstIncludeRevenueGroup.ClearSelection();
                                lstExcludedRevenueGroup.Items.Remove(lstExcludedRevenueGroup.Items[i]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        /// <summary>
        /// Moves all include items.
        /// </summary>
        /// <param name="isAddAll">if set to <c>true</c> [is add all].</param>
        /// <param name="panel">The panel.</param>
        private void MoveAllIncludeItems(bool isAddAll, string panel)
        {
            try
            {
                if (panel == "Discount")
                {
                    if (isAddAll)
                    {
                        for (int i = lstIncludeDiscount.Items.Count - 1; i >= 0; i--)
                        {
                            lstExcludeDiscount.Items.Add(lstIncludeDiscount.Items[i]);
                            lstExcludeDiscount.ClearSelection();
                            lstIncludeDiscount.Items.Remove(lstIncludeDiscount.Items[i]);

                        }

                    }
                    else
                    {
                        for (int i = lstExcludeDiscount.Items.Count - 1; i >= 0; i--)
                        {
                            lstIncludeDiscount.Items.Add(lstExcludeDiscount.Items[i]);
                            lstIncludeDiscount.ClearSelection();
                            lstExcludeDiscount.Items.Remove(lstExcludeDiscount.Items[i]);

                        }
                    }
                }
                else
                {
                    if (isAddAll)
                    {
                        for (int i = lstIncludeRevenueGroup.Items.Count - 1; i >= 0; i--)
                        {
                            lstExcludedRevenueGroup.Items.Add(lstIncludeRevenueGroup.Items[i]);
                            lstExcludedRevenueGroup.ClearSelection();
                            lstIncludeRevenueGroup.Items.Remove(lstIncludeRevenueGroup.Items[i]);

                        }

                    }
                    else
                    {
                        for (int i = lstExcludedRevenueGroup.Items.Count - 1; i >= 0; i--)
                        {
                            lstIncludeRevenueGroup.Items.Add(lstExcludedRevenueGroup.Items[i]);
                            lstIncludeRevenueGroup.ClearSelection();
                            lstExcludedRevenueGroup.Items.Remove(lstExcludedRevenueGroup.Items[i]);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }
        #endregion

        #region Add/Remove Discount
        //btnAddDiscountOne
        /// <summary>
        /// Handles the Click event of the btnAddDiscountOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddDiscountOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "Discount");
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnAddDiscountAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddDiscountAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "Discount");
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveDiscountAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemoveDiscountAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "Discount");
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveDiscountOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemoveDiscountOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "Discount");
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        #endregion

        #region Search Discount/Terminal Group
        /// <summary>
        /// Handles the Click event of the btnIncludedSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnIncludedSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ddlProperty.SelectedValue) && !string.IsNullOrWhiteSpace(ddlRevenueCenterGroup.SelectedValue))
            {
                SetIncludedDiscounts();

                List<DiscountGroup> includedList;
                ListBoxToListDiscount(lstIncludeDiscount, out includedList);
                includedList = includedList.FindAll(x => x.DiscountName.ToLower().Contains(txtIncludeDiscountSearch.Text.ToLower()));

                lstIncludeDiscount.Items.Clear();
                lstIncludeDiscount.DataSource = includedList;
                lstIncludeDiscount.DataBind();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(ddlProperty.SelectedValue))
                {
                    lblMessageGroup.Text = "Please select a Property.";
                }
                else
                {
                    lblMessageGroup.Text = "Please select a Revenue Center Group.";
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnExcludedSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnExcludedSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ddlProperty.SelectedValue) && !string.IsNullOrWhiteSpace(ddlRevenueCenterGroup.SelectedValue))
            {
                SetExcludedDiscounts();

                long terminalGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
                long propertyID = Convert.ToInt64(ddlProperty.SelectedValue);

                List<DiscountGroup> lstIncludedDiscounts;
                lstIncludedDiscounts = TerminalDiscountManager.GetActiveDiscountGroupListData(terminalGroupID, propertyID);

                List<DiscountGroup> lstExcludedDiscounts;
                ListBoxToListDiscount(lstExcludeDiscount, out lstExcludedDiscounts);

                //Removing the Discounts from Excluded List which are already there in the Included List.
                foreach (DiscountGroup dg in lstIncludedDiscounts)
                {
                    DiscountGroup exclude = lstExcludedDiscounts.Where(x => x.DiscountId == dg.DiscountId).FirstOrDefault();
                    if (exclude != null)
                    {
                        lstExcludedDiscounts.Remove(exclude);
                    }
                }

                lstExcludedDiscounts = lstExcludedDiscounts.FindAll(x => x.DiscountName.ToLower().Contains(txtExcludeDiscountSearch.Text.ToLower()));

                lstExcludeDiscount.Items.Clear();
                lstExcludeDiscount.DataSource = lstExcludedDiscounts;
                lstExcludeDiscount.DataBind();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(ddlProperty.SelectedValue))
                {
                    lblMessageGroup.Text = "Please select a Property.";
                }
                else
                {
                    lblMessageGroup.Text = "Please select a Revenue Center Group.";
                }
            }
        }

        protected void btnIncludeRevenueSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ddlProperty.SelectedValue) && !string.IsNullOrWhiteSpace(ddlActiveDiscount.SelectedValue))
            {
                SetIncludedRevenueGroup();

                List<TerminalGroupDiscount> includedList;
                ListBoxToListTerminalGroup(lstIncludeRevenueGroup, out includedList);
                includedList = includedList.FindAll(x => x.GroupName.ToLower().Contains(txtIncludeRevenueSearch.Text.ToLower()));

                lstIncludeRevenueGroup.Items.Clear();
                lstIncludeRevenueGroup.DataSource = includedList;
                lstIncludeRevenueGroup.DataBind();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(ddlProperty.SelectedValue))
                {
                    lblMessageGroup.Text = "Please select a Property.";
                }
                else
                {
                    lblMessageGroup.Text = "Please select a Discount.";
                }
            }
        }

        protected void btnNotIncludeRevenueSearch_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ddlProperty.SelectedValue) && !string.IsNullOrWhiteSpace(ddlActiveDiscount.SelectedValue))
            {
                SetExcludedRevenueGroup();

                long discountID = Convert.ToInt64(ddlActiveDiscount.SelectedValue);
                long propertyID = Convert.ToInt64(ddlProperty.SelectedValue);

                List<TerminalGroupDiscount> lstIncludedRevGroup;
                lstIncludedRevGroup = TerminalDiscountManager.GetTerminalDiscountGroupsByID(propertyID, discountID);

                List<TerminalGroupDiscount> lstExcludedRevGroup;
                ListBoxToListTerminalGroup(lstExcludedRevenueGroup, out lstExcludedRevGroup);

                //Removing the Discounts from Excluded List which are already there in the Included List.
                foreach (TerminalGroupDiscount dg in lstIncludedRevGroup)
                {
                    TerminalGroupDiscount exclude = lstExcludedRevGroup.Where(x => x.TerminalGroupID == dg.TerminalGroupID).FirstOrDefault();
                    if (exclude != null)
                    {
                        lstExcludedRevGroup.Remove(exclude);
                    }
                }

                lstExcludedRevGroup = lstExcludedRevGroup.FindAll(x => x.GroupName.ToLower().Contains(txtNotIncludeRevenueSearch.Text.ToLower()));

                lstExcludedRevenueGroup.Items.Clear();
                lstExcludedRevenueGroup.DataSource = lstExcludedRevGroup;
                lstExcludedRevenueGroup.DataBind();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(ddlProperty.SelectedValue))
                {
                    lblMessageGroup.Text = "Please select a Property.";
                }
                else
                {
                    lblMessageGroup.Text = "Please select a Discount.";
                }
            }
        }
        #endregion
    }
}