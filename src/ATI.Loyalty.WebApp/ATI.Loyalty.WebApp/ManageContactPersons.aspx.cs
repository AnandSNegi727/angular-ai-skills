using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageContactPersons : BasePage
    {
        enum RowIndex { No = 0, ContactID = 1, ContactName = 2, ContactEmail = 3,ContactExtension=4, ContactPhone = 5, ContactType = 6}
        protected void Page_Load(object sender, EventArgs e)
        {
            BindExistingContactPersons(uc_CustomGridview1);
        }

        protected void uc_CustomGridview1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[1].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[1].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Visible = false;
            }
            // Set Header text 
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.ContactName].Text = "Name";
                e.Row.Cells[(int)RowIndex.ContactEmail].Text = "Email";
                e.Row.Cells[(int)RowIndex.ContactExtension].Text = "Ext";
                e.Row.Cells[(int)RowIndex.ContactPhone].Text = "Phone Number";
                e.Row.Cells[(int)RowIndex.ContactType].Text = "Contact Type";
            }
        }

        protected void uc_CustomGridview1_PageIndexChanged(object sender, EventArgs e)
        {

        }

        protected void uc_CustomGridview1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void uc_CustomGridview1_Deleting(object sender, EventArgs e)
        {

        }
        protected void btnAddContactPerson_Click(object sender, EventArgs e)
        {
            string header = "Add/Update Contact Person";
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AddContactPerson", "ShowModal('" + header + "');", true);
            BindExistingContactPersons(SearchContactGrid);
            upAddContactPersonPopUp.Update();
        }

        private void BindExistingContactPersons(uc_CustomGridview uc_CustomGridview,int groupId=0)
        {
            try
            {
                List<Contacts> existingPointOfContacts = new List<Contacts>();
                existingPointOfContacts.Add(new Contacts { ContactID = 1, ContactName = "Gaurav Baid", ContactEmail = "baid.gaurav@aristocrat.com",ContactExtension="1089", ContactPhone = "(134)567-1234", ContactType = "Work" });
                existingPointOfContacts.Add(new Contacts { ContactID = 2, ContactName = "Mayank Gaur", ContactEmail = "gaur.mayank@aristocrat.com",ContactExtension="1567", ContactPhone = "(144)897-8970", ContactType = "Work" });
                existingPointOfContacts.Add(new Contacts { ContactID = 3, ContactName = "Shivangi Aggarwal", ContactEmail = "aggarwal.shivangi@aristocrat.com",ContactExtension="1456", ContactPhone = "(143)567-6786", ContactType = "Work" });
                uc_CustomGridview.DataSource = null;
                uc_CustomGridview.DataSource = existingPointOfContacts.Select(x => new { x.ContactID, x.ContactName, x.ContactEmail,x.ContactExtension, x.ContactPhone, x.ContactType }).ToList();
                uc_CustomGridview.DataKeyNames = new string[] { "ContactID" };
                uc_CustomGridview.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        protected void SearchContactGrid_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void SearchContactGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[1].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[1].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[1].Visible = false;
            }
            // Set Header text 
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.ContactName].Text = "Name";
                e.Row.Cells[(int)RowIndex.ContactEmail].Text = "Email";
                e.Row.Cells[(int)RowIndex.ContactExtension].Text = "Ext";
                e.Row.Cells[(int)RowIndex.ContactPhone].Text = "Phone Number";
                e.Row.Cells[(int)RowIndex.ContactType].Text = "Contact Type";
            }
        }
    }
}