using Api.ResponseModel;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonSharedRef = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageContactPersons : BasePage
    {
        #region Private Constants

        private const string USER_SESSION_DATA = "UserSessionData";

        #endregion

        #region Private Variables
        public List<ContactTypes> ContactTypes
        {
            get
            {
                return (ViewState["Contact_Types"] != null) ? (List<ContactTypes>)ViewState["Contact_Types"] : null;
            }
            set
            {
                ViewState["Contact_Types"] = value;
            }
        }

        public List<int> ContactIdsToAdd
        {
            get
            {
                return (ViewState["ContactIdsToAdd"] != null) ? (List<int>)ViewState["ContactIdsToAdd"] : null;
            }
            set
            {
                ViewState["ContactIdsToAdd"] = value;
            }
        }
        private List<Contacts> GroupContacts
        {
            get => (ViewState["GroupContacts"] != null) ? (List<Contacts>)ViewState["GroupContacts"] : new List<Contacts>();
            set => ViewState["GroupContacts"] = value;
        }

        private List<Contacts> MasterContacts
        {
            get => (ViewState["MasterContacts"] != null) ? (List<Contacts>)ViewState["MasterContacts"] : new List<Contacts>();
            set => ViewState["MasterContacts"] = value;
        }

        private int ContactIdToUpdate
        {
            get => (ViewState["ContactIdToUpdate"] != null) ? (int)ViewState["ContactIdToUpdate"] : 0;
            set => ViewState["ContactIdToUpdate"] = value;
        }

        private int PageIndex
        {
            get => (ViewState["SearchContactPageIndex"] != null) ? (int)ViewState["SearchContactPageIndex"] : 0;
            set => ViewState["SearchContactPageIndex"] = value;
        }
        #endregion
        enum RowIndex { No = 0, ContactID = 1, GroupContactID = 2, GroupMasterID = 3, ContactName = 4, ContactEmail = 5, ContactPhone = 6, ContactExtension = 7, ContactType = 8, Active = 9, ContactTypeID = 10, Top = 11, Skip = 12 }
        enum GroupContactsRowIndex { No = 0, ContactID = 1, GroupContactID = 2, GroupMasterID = 3, ContactName = 4, ContactEmail = 5, ContactPhone = 6, ContactExtension = 7, ContactType = 8, ContactTypeID = 9, Top = 10, Skip = 11 }

        protected void Page_Load(object sender, EventArgs e)
        {
            int masterGroupId = 0;
            var masterGroup = (ATI.Loyalty.Models.BO.Group.Group)Session["GroupInfo"];
            if (masterGroup != null)
            {
                masterGroupId = masterGroup.GroupMasterID;
            }
            if (!IsPostBack)
            {
                lblErrorMainMessage.Text = String.Empty;
                GetContactTypes();
                BindExistingContactPersons(masterGroupId);
            }
            else
            {
                BindGroupContactsGrid(ToDataTable(GroupContacts));
                BindSearchContactsGrid(ToDataTable(MasterContacts));
            }
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        private void GetContactTypes()
        {
            try
            {
                List<ContactTypes> contactTypes = ApiHelper.RestApiAccess.GetContactType();
                if (contactTypes != null && contactTypes.Count > 0)
                {
                    ContactTypes = contactTypes;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }
        protected void uc_CustomGridview1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)GroupContactsRowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Top].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Skip].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupMasterID].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)GroupContactsRowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Top].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Skip].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactName].ToolTip = e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text = e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text.Length > 20 ? e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].ToolTip = e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text = e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text.Length > 20 ? e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupMasterID].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)GroupContactsRowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Top].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.Skip].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)GroupContactsRowIndex.GroupMasterID].Visible = false;
            }
            // Set Header text 
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)GroupContactsRowIndex.ContactName].Text = Localize("NAME");
                e.Row.Cells[(int)GroupContactsRowIndex.ContactEmail].Text = Localize("EMAIL");
                e.Row.Cells[(int)GroupContactsRowIndex.ContactExtension].Text = Localize("EXT");
                e.Row.Cells[(int)GroupContactsRowIndex.ContactPhone].Text = Localize("PHONE_NUMBER");
                e.Row.Cells[(int)GroupContactsRowIndex.ContactType].Text = Localize("PHONE_TYPE");
            }
        }

        protected void uc_CustomGridview1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            var rowIndex = gridView.SelectedIndex;
            hdnRowIndex.Value = rowIndex.ToString();
            BindGroupContactsGrid(ToDataTable(GroupContacts));
        }

        protected void uc_CustomGridview1_Deleting(object sender, EventArgs e)
        {
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
            int.TryParse(hdnRowIndex.Value, out int rowIndex);
            int masterGroupId = 0;
            var masterGroup = (ATI.Loyalty.Models.BO.Group.Group)Session["GroupInfo"];
            if (masterGroup != null)
            {
                masterGroupId = masterGroup.GroupMasterID;
            }
            if (GroupContacts?.Any() == true)
            {
                var deletedGroupContact = GroupContacts[rowIndex - 1];
                GroupContacts.RemoveAt(rowIndex - 1);
                if (MasterContacts?.Any() == true)
                {
                    if (deletedGroupContact != null)
                    {
                        MasterContacts.Add(deletedGroupContact);
                    }
                }
                //Put the data
                long result = ApiHelper.RestApiAccess.AddContactsToGroup(GroupContacts.Select(x => x.ContactID).ToList(), masterGroupId);
                if (result > 0)
                {
                    BindGroupContactsGrid(ToDataTable(GroupContacts));
                }
            }
        }
        protected void btnAddContactPerson_Click(object sender, EventArgs e)
        {
            string header = Localize("ADD_CONTACT_PERSON");
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AddContactPerson", "ShowModal('" + header + "');", true);
                BindContactTypeDropdown();
                ResetControls(true, true);
                SearchContactGrid.ResetPageIndex();
                BindMasterContactPersons();
                upAddContactPersonPopUp.Update();
                BindGroupContactsGrid(ToDataTable(GroupContacts));

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }


        private void ResetControls(bool emptyMasterContacts = false, bool emptyContactIds = false)
        {
            txtContactName.Text = String.Empty;
            txtEmail.Text = String.Empty;
            txtPhone.Text = String.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "txtPhonesetmask", "SetInputMask();", true);
            txExt.Text = String.Empty;
            ddlContactType.SelectedIndex = 0;
            lblErrorMessage.Text = String.Empty;
            txtSearchContact.Text = String.Empty;
            txtSearchEmail.Text = String.Empty;
            txtSearchPhone.Text = String.Empty;
            ContactIdsToAdd = emptyContactIds ? null : ContactIdsToAdd;
            MasterContacts = emptyMasterContacts ? null : MasterContacts;
            ContactIdToUpdate = 0;
        }
        private void BindContactTypeDropdown()
        {
            ddlContactType.DataSource = ContactTypes;
            ddlContactType.DataTextField = "ContactTypeName";
            ddlContactType.DataValueField = "ContactTypeID";
            ddlContactType.DataBind();
        }

        public void BindExistingContactPersons(int masterGroupId)
        {
            try
            {
                List<Contacts> lstPointOfContacts = new List<Contacts>();
                lstPointOfContacts = ApiHelper.RestApiAccess.GetContactsByGroupMasterId(masterGroupId);
                foreach (Contacts contact in lstPointOfContacts)
                {
                    contact.ContactType = ContactTypes?.Where(x => x.ContactTypeID == contact.ContactTypeID)?.FirstOrDefault().ContactTypeName;
                }
                GroupContacts = lstPointOfContacts;
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
            catch (Exception ex)
            {
                lblErrorMainMessage.Text = Localize("ERROR_LOADING_GROUP_CONTACTS");
                lblErrorMainMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                BindGroupContactsGrid(ToDataTable(new List<Contacts>()));
            }

        }

        private void BindMasterContactPersons(int skip = 0)
        {
            List<Contacts> lstPointOfContacts = new List<Contacts>();
            try
            {
                lstPointOfContacts = ApiHelper.RestApiAccess.GetMasterContactTypes(!string.IsNullOrEmpty(txtSearchContact.Text.Trim()) ? txtSearchContact.Text : null, null, null, 50, skip);
                foreach (Contacts contact in lstPointOfContacts)
                {
                    contact.ContactType = ContactTypes?.FirstOrDefault(x => x.ContactTypeID == contact.ContactTypeID)?.ContactTypeName;
                }
                lstPointOfContacts.RemoveAll(item => GroupContacts.Any(item2 => item.ContactID == item2.ContactID));
                if (MasterContacts?.Any() == true)
                {
                    MasterContacts.AddRange(lstPointOfContacts);

                }
                else
                {
                    MasterContacts = lstPointOfContacts;
                }
                MasterContacts = MasterContacts.DistinctBy(x => x.ContactID).ToList();
                BindSearchContactsGrid(ToDataTable(MasterContacts));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblErrorMessage.Text = Localize("ERROR_LOADING_MASTER_CONTACTS");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                BindSearchContactsGrid(ToDataTable(new List<Contacts>()));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }

        }

        private void BindGroupContactsGrid(DataTable dt)
        {
            GroupContactsGrid.DownloadEnabled = dt != null && dt.Rows.Count > 0;
            GroupContactsGrid.DataSource = dt;
            GroupContactsGrid.DataKeyNames = new string[] { "ContactID" };
            GroupContactsGrid.DataBind();
        }

        private void BindSearchContactsGrid(DataTable dt)
        {
            SearchContactGrid.DownloadEnabled = dt != null && dt.Rows.Count > 0;
            SearchContactGrid.DataSource = dt;
            SearchContactGrid.DataKeyNames = new string[] { "ContactID" };
            SearchContactGrid.DataBind();
        }

        private DataTable ToDataTable<T>(List<T> items)
        {
            items = items.Distinct().ToList();
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRowIndex = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnRowIndex.Value, out int rowIndex);
                if (ContactIdsToAdd == null)
                {
                    ContactIdsToAdd = new List<int>();
                }
                if (rowIndex > 0)
                {
                    int? idToRemoveOrAdd = MasterContacts[rowIndex - 1]?.ContactID;
                    if (idToRemoveOrAdd != null && idToRemoveOrAdd.HasValue)
                    {
                        if (ContactIdsToAdd.Contains(idToRemoveOrAdd.Value))
                        {
                            ContactIdsToAdd.Remove(idToRemoveOrAdd.Value);
                        }
                        else
                        {
                            ContactIdsToAdd.Add(idToRemoveOrAdd.Value);
                        }
                    }

                }
                BindSearchContactsGrid(ToDataTable(MasterContacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void SearchContactGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.Top].Visible = false;
                e.Row.Cells[(int)RowIndex.Skip].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)RowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.Top].Visible = false;
                e.Row.Cells[(int)RowIndex.Skip].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)RowIndex.ContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.ContactTypeID].Visible = false;
                e.Row.Cells[(int)RowIndex.Top].Visible = false;
                e.Row.Cells[(int)RowIndex.Skip].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupContactID].Visible = false;
                e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                e.Row.Cells[(int)RowIndex.ContactName].ToolTip = e.Row.Cells[(int)RowIndex.ContactName].Text;
                e.Row.Cells[(int)RowIndex.ContactName].Text = e.Row.Cells[(int)RowIndex.ContactName].Text.Length > 20 ? e.Row.Cells[(int)RowIndex.ContactName].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)RowIndex.ContactName].Text;
                e.Row.Cells[(int)RowIndex.ContactEmail].ToolTip = e.Row.Cells[(int)RowIndex.ContactEmail].Text;
                e.Row.Cells[(int)RowIndex.ContactEmail].Text = e.Row.Cells[(int)RowIndex.ContactEmail].Text.Length > 20 ? e.Row.Cells[(int)RowIndex.ContactEmail].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)RowIndex.ContactEmail].Text;
                CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                chkActive.Checked = ContactIdsToAdd != null && ContactIdsToAdd.Contains(Convert.ToInt32(e.Row.Cells[(int)RowIndex.ContactID].Text));

            }
            // Set Header text 
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.ContactName].Text = Localize("NAME");
                e.Row.Cells[(int)RowIndex.ContactEmail].Text = Localize("EMAIL");
                e.Row.Cells[(int)RowIndex.ContactExtension].Text = Localize("EXT");
                e.Row.Cells[(int)RowIndex.ContactPhone].Text = Localize("PHONE_NUMBER");
                e.Row.Cells[(int)RowIndex.ContactType].Text = Localize("PHONE_TYPE");
            }
        }

        protected void SearchContactGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;
            if (row.RowType == DataControlRowType.DataRow)
            {
                hdnRowIndex.Value = row.RowIndex.ToString();
            }
            txtContactName.Text = row.Cells[(int)RowIndex.ContactName].ToolTip == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.ContactName].ToolTip;
            txtEmail.Text = row.Cells[(int)RowIndex.ContactEmail].ToolTip == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.ContactEmail].ToolTip;
            txtPhone.Text = row.Cells[(int)RowIndex.ContactPhone].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.ContactPhone].Text;
            txExt.Text = row.Cells[(int)RowIndex.ContactExtension].Text == "&nbsp;" ? String.Empty : row.Cells[(int)RowIndex.ContactExtension].Text;
            ddlContactType.SelectedValue = MasterContacts != null && MasterContacts.Any() ? MasterContacts.Where(x => x.ContactID.ToString() == row.Cells[(int)RowIndex.ContactID].Text)?.FirstOrDefault().ContactTypeID.ToString() : "1";
            ContactIdToUpdate = Convert.ToInt32(row.Cells[(int)RowIndex.ContactID].Text);
            BindSearchContactsGrid(ToDataTable(MasterContacts));
            BindGroupContactsGrid(ToDataTable(GroupContacts));
        }

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            try
            {
                int masterGroupId = 0;
                var masterGroup = (ATI.Loyalty.Models.BO.Group.Group)Session["GroupInfo"];
                if (masterGroup != null)
                {
                    masterGroupId = masterGroup.GroupMasterID;
                }
                if (ContactIdsToAdd?.Any() == true)
                {
                    if (GroupContacts.Count + ContactIdsToAdd.Count > 4)
                    {
                        lblErrorMessage.Text = Localize("MAX_CONTACTS_ERROR");
                        lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        BindSearchContactsGrid(ToDataTable(MasterContacts));
                        BindGroupContactsGrid(ToDataTable(GroupContacts));
                    }
                    else
                    {
                        List<int> contactsToBeAdded = new List<int>();
                        foreach (Contacts contact in GroupContacts)
                        {
                            contactsToBeAdded.Add(contact.ContactID);
                        }
                        contactsToBeAdded.AddRange(ContactIdsToAdd);
                        long result = ApiHelper.RestApiAccess.AddContactsToGroup(contactsToBeAdded, masterGroupId);
                        if (result > 0)
                        {
                            GroupContacts.Clear();
                            if (ContactIdsToAdd?.Any() == true)
                            {
                                foreach (int id in ContactIdsToAdd)
                                {
                                    if (MasterContacts?.FirstOrDefault(x => x.ContactID == id) != null)
                                    {
                                        MasterContacts.Remove(MasterContacts?.FirstOrDefault(x => x.ContactID == id));
                                    }
                                }
                            }
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AddContactPerson", "HideModal('" + String.Empty + "');", true);
                            BindExistingContactPersons(masterGroupId);
                        }
                        else
                        {
                            //Error
                            BindSearchContactsGrid(ToDataTable(MasterContacts));
                        }
                    }
                }
                else
                {
                    BindGroupContactsGrid(ToDataTable(GroupContacts));
                    BindSearchContactsGrid(ToDataTable(MasterContacts));
                }
            }

            catch (Exception ex)
            {
                lblErrorMessage.Text = Localize("ERROR_ADDING_CONTACTS_TO_GROUP");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                BindSearchContactsGrid(ToDataTable(MasterContacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
        }

        private bool ValidateControls()
        {
            Regex rx = new Regex(AppConstants.MatchPhonePattern);
            bool result = true;
            if(string.IsNullOrEmpty(txtContactName.Text.Trim()))
            {
                lblErrorMessage.Text = Localize("CONTACT_NAME_CANNOT_EMPTY");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtPhone.Text.Length > 0 && txtPhone.Text.Length < 7)
            {
                lblErrorMessage.Text = Localize("TELEPHONE_SHORT_ERROR");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtPhone.Text.Length > 14)
            {
                lblErrorMessage.Text = Localize("TELEPHONE_LONG_ERROR");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtPhone.Text.Length > 0 && !rx.IsMatch(txtPhone.Text))
            {
                lblErrorMessage.Text = Localize("TELEPHONE_NOT_VALID");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (!string.IsNullOrEmpty(txtEmail.Text) && FormValidator.IsValidSpecificEmail(txtEmail.Text, lblErrorMessage, "Email Address"))
            {
                lblErrorMessage.Text = Localize("EMAIL_NOT_VALID");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (!string.IsNullOrEmpty(txtContactName.Text.Trim())
                && txtContactName.Text.ContainsSpecificSpecialCharacters())
            {
                lblErrorMessage.Text = Localize("CONTACT_NAME_CANNOT_CONTAIN_SPECIAL_CHARACTER");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (string.IsNullOrEmpty(txtPhone.Text) && !string.IsNullOrEmpty(txExt.Text))
            {
                lblErrorMessage.Text = Localize("EXT_WITHOUT_PHONE_ERROR");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (string.IsNullOrEmpty(txtEmail.Text) && string.IsNullOrEmpty(txtPhone.Text) && string.IsNullOrEmpty(txtContactName.Text))
            {
                lblErrorMessage.Text = Localize("ALL_DETAILS_EMPTY_ERROR");
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return result;
        }

        protected void btnAddUpdate_Click(object sender, EventArgs e)
        {
            int result = -1;
            Contacts contact = new Contacts();
            contact.ContactEmail = txtEmail.Text;
            contact.ContactExtension = txExt.Text;
            contact.ContactPhone = txtPhone.Text;
            contact.ContactName = txtContactName.Text;
            contact.ContactTypeID = Convert.ToInt16(ddlContactType.SelectedValue);
            contact.ContactType = ddlContactType.SelectedItem.Text;
            try
            {
                bool isValidated = ValidateControls();
                if (isValidated)
                {
                    if (ContactIdToUpdate > 0)
                    {
                        contact.ContactID = ContactIdToUpdate;
                        result = (int)ApiHelper.RestApiAccess.UpdatePointOfContact(contact, contact.ContactID);
                    }
                    else
                    {
                        result = (int)ApiHelper.RestApiAccess.CreatePointOfContact(contact);
                        contact.ContactID = result;
                    }
                    if (ContactIdsToAdd != null && ContactIdsToAdd.Contains(contact.ContactID))
                    {
                        ContactIdsToAdd.Remove(contact.ContactID);
                    }
                    if (ContactIdsToAdd == null)
                    {
                        ContactIdsToAdd = new List<int>();
                    }
                    ContactIdsToAdd.Add(contact.ContactID);
                    if (ContactIdToUpdate > 0)
                    {
                        MasterContacts.Remove(MasterContacts.Where(x => x.ContactID == ContactIdToUpdate).FirstOrDefault());
                    }
                    MasterContacts.Insert(0, contact);
                    ResetControls();
                    lblErrorMessage.Text = ContactIdToUpdate > 0 ? Localize("CONTACT_UPDATED_SUCCESSFULLY") : Localize("CONTACT_ADDED_SUCCESSFULLY"); ;
                    lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                }
                BindSearchContactsGrid(ToDataTable(MasterContacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
            catch (Exception ex)
            {
                ErrorModel errorModel = null;
                bool IsSucess = TryParseHttpResponseExceptionMessage(ex.Message, out errorModel);
                if (IsSucess && errorModel != null)
                {
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblErrorMessage.Text = errorModel.Detail;
                }
                else
                {
                    lblErrorMessage.Text = "Error, see log for more details.";
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    CommonSharedRef.LoggingManager.WriteError(ex.Message);
                }
                BindSearchContactsGrid(ToDataTable(MasterContacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
        }

        private bool TryParseHttpResponseExceptionMessage(string ExceptionMessage, out ErrorModel errorModel)
        {
            bool ParseSucess = false;
            errorModel = null;
            try
            {
                if (!string.IsNullOrEmpty(ExceptionMessage))
                {
                    string[] errors = ExceptionMessage.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                    if (errors != null && errors.Length == 3)
                    {
                        var apiResponseModelInstance = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResponseModel<string>>(errors[2]);
                        if (apiResponseModelInstance != null && !apiResponseModelInstance.Success && apiResponseModelInstance.Errors.Count > 0)
                        {
                            ErrorModel errorModelInstance = apiResponseModelInstance.Errors[0];
                            if (errorModelInstance != null && (Convert.ToInt32(errorModelInstance.ErrorCode) == 90069))
                            {
                                errorModel = errorModelInstance;
                                ParseSucess = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonSharedRef.LoggingManager.WriteError(ex);
            }
            return ParseSucess;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<Contacts> contacts = ApiHelper.RestApiAccess.GetMasterContactTypes(txtSearchContact.Text.Trim(), txtSearchEmail.Text, txtSearchPhone.Text, 50, 0);
                foreach (Contacts contact in contacts)
                {
                    contact.ContactType = ContactTypes?.Where(x => x.ContactTypeID == contact.ContactTypeID)?.FirstOrDefault().ContactTypeName;
                }
                contacts.RemoveAll(item => GroupContacts.Any(item2 => item.ContactID == item2.ContactID));
                MasterContacts = contacts;
                BindSearchContactsGrid(ToDataTable(contacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        protected void SearchContactGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            PageIndex = e.NewPageIndex;
            BindSearchContactsGrid(ToDataTable(MasterContacts));
            BindGroupContactsGrid(ToDataTable(GroupContacts));

        }
        protected void SearchContactGrid_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            int pageCount = 0;
            int mod = MasterContacts.Count % 5;
            if (mod == 0)
            {
                pageCount = Convert.ToInt32(MasterContacts.Count / 5);
            }
            else
            {
                pageCount = Convert.ToInt32(MasterContacts.Count / 5) + 1;
            }
            if (PageIndex + 1 == pageCount)
            {
                skip = SearchContactGrid.PageSize * pageCount * ((PageIndex + 1) / pageCount);
            }
            if (skip == 0)
            {
                BindSearchContactsGrid(ToDataTable(MasterContacts));
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
            else
            {
                BindMasterContactPersons(skip);
                BindGroupContactsGrid(ToDataTable(GroupContacts));
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            ContactIdToUpdate = 0;
            BindSearchContactsGrid(ToDataTable(MasterContacts));
            BindGroupContactsGrid(ToDataTable(GroupContacts));
        }

        protected void GroupContactsGrid_lnkDownloadClick(object sender, EventArgs e)
        {
            int masterGroupId = 0;
            var masterGroup = (ATI.Loyalty.Models.BO.Group.Group)Session["GroupInfo"];
            if (masterGroup != null)
            {
                masterGroupId = masterGroup.GroupMasterID;
            }
            if (masterGroupId > 0)
            {
                List<Contacts> lstPointOfContacts = new List<Contacts>();
                lstPointOfContacts = ApiHelper.RestApiAccess.GetContactsByGroupMasterId(masterGroupId);

                if (lstPointOfContacts != null && lstPointOfContacts.Any())
                    ModifyDownloadGridData(GroupContactsGrid, lstPointOfContacts);              
            }
        }

        protected void SearchContactGrid_lnkDownloadClick(object sender, EventArgs e)
        {
            List<Contacts> lstPointOfContacts = new List<Contacts>();
            lstPointOfContacts = ApiHelper.RestApiAccess.
                                 GetMasterContactTypes(!string.IsNullOrEmpty(txtSearchContact.Text.Trim()) ? txtSearchContact.Text : null,
                                                       !string.IsNullOrEmpty(txtSearchEmail.Text.Trim()) ? txtSearchEmail.Text : null,
                                                       !string.IsNullOrEmpty(txtSearchPhone.Text.Trim()) ? txtSearchPhone.Text : null,
                                                       Int32.MaxValue, 0);

            if (lstPointOfContacts != null && lstPointOfContacts.Any())
                ModifyDownloadGridData(SearchContactGrid, lstPointOfContacts);           
        }

        private void ModifyDownloadGridData(uc_CustomGridview uc_CustomGridview, List<Contacts> lstPointOfContacts)
        {
            foreach (Contacts contact in lstPointOfContacts)
            {
                contact.ContactType = ContactTypes?.Where(x => x.ContactTypeID == contact.ContactTypeID)?.FirstOrDefault().ContactTypeName;
            }

            uc_CustomGridview.DownloadGridData = ToDataTable(lstPointOfContacts);

            //Removing unnecessary column
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.ContactID.GetDisplayName());
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.GroupContactID.GetDisplayName());
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.GroupMasterID.GetDisplayName());
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.ContactTypeID.GetDisplayName());
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.Top.GetDisplayName());
            uc_CustomGridview.DownloadGridData.Columns.Remove(RowIndex.Skip.GetDisplayName());

            //Renaming column
            uc_CustomGridview.DownloadGridData.Columns[RowIndex.ContactName.GetDisplayName()].ColumnName = Localize("NAME");
            uc_CustomGridview.DownloadGridData.Columns[RowIndex.ContactEmail.GetDisplayName()].ColumnName = Localize("EMAIL");
            uc_CustomGridview.DownloadGridData.Columns[RowIndex.ContactExtension.GetDisplayName()].ColumnName = Localize("EXT");
            uc_CustomGridview.DownloadGridData.Columns[RowIndex.ContactPhone.GetDisplayName()].ColumnName = Localize("PHONE_NUMBER");
            uc_CustomGridview.DownloadGridData.Columns[RowIndex.ContactType.GetDisplayName()].ColumnName = Localize("PHONE_TYPE");
        }
    }
}