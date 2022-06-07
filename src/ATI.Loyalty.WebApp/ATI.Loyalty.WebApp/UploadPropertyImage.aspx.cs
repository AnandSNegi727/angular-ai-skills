using System;
using System.Web.UI;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Manager;
using System.IO;

namespace ATI.Loyalty.WebApp
{
    public partial class UploadPropertyImage : System.Web.UI.Page
    {
        #region Variables and Declration        
        private SessionInfo _objSessionInfo;
        private GroupPermissionInfo _objGroupPermission;
        readonly PropertyManager _objPropertyManager = new PropertyManager();
        #endregion

        private void BindProperty()
        {
            try
            {
                var dsProperty = _objPropertyManager.GetAllProperty(0);
                if (dsProperty.Tables.Count > 0)
                {
                    if (dsProperty.Tables[0].Rows.Count > 0)
                    {
                        ViewState["PropertyDataset"] = dsProperty;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperty", "Upload Property Images", ex.Message);
            }
        }

        private void LoadPropertyImageData(long propertyId)
        {
            PropertyManager propManager = new PropertyManager();
            PropertyImage propertyImageInfo = propManager.GetPropertyImageByPropertyID(propertyId);

            if (propertyImageInfo == null)
            {
                imgProperty.Attributes.Add("src", "");
                ViewState["IsAlreadyExist"] = false;
                return;
            }
            if (propertyImageInfo.PropImage == null) return;
            //Create Base64String from MemoryStream
            //Remember to add data:image/jpeg;base64
            string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(propertyImageInfo.PropImage));
            //Add attribute "src" to asp:image control and assign base64String as its value
            imgProperty.Attributes.Add("src", base64String);
            ViewState["IsAlreadyExist"] = true;
        }

        private void SearchProperty()
        {
            DataSet dsProperty = new DataSet();
            try
            {
                dsProperty = _objPropertyManager.GetAllProperty(0);
                if (dsProperty.Tables.Count > 0 && dsProperty.Tables[0].Rows.Count > 0)
                {
                    DataSet dsFilteredProperty = new DataSet();
                    DataTable dtFilteredTable = new DataTable();

                    DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
                    dtFilteredTable.Columns.Add(dc1);

                    DataColumn dc2 = new DataColumn("PropertyName", typeof(string));
                    dtFilteredTable.Columns.Add(dc2);

                    string search = txtFilter.Text.Trim().ToLower();

                    //Copy the dataset but omit entries that don't have the filter criteria.
                    foreach (DataRow row in dsProperty.Tables[0].Rows)
                    {
                        if (row["PropertyName"].ToString().ToLower().Contains(search))
                        {
                            DataRow newRow = dtFilteredTable.NewRow();
                            newRow["PropertyID"] = row["PropertyID"];
                            newRow["PropertyName"] = row["PropertyName"];
                            dtFilteredTable.Rows.Add(newRow);
                        }
                    }

                    dsFilteredProperty.Tables.Add(dtFilteredTable);

                    if (dsFilteredProperty.Tables[0].Rows.Count > 0)
                    {
                        lstProperty.DataSource = dsFilteredProperty;
                        lstProperty.DataTextField = "PropertyName";
                        lstProperty.DataValueField = "PropertyID";
                        lstProperty.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "No Propertys match search criteria.";
                    }
                }
                else
                {
                    //No Propertys returned.
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ConfigurationPropertySlice", ex.Message);
            }
            btnSave.Visible = false;
        }

        private void DisplayProperty(long PropertyID)
        {
            DataSet dsProperty = (DataSet)ViewState["PropertyDataset"];

            //Search for the given Property ID.
            DataRow row = null;
            for (int i = 0; i < dsProperty.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt64(dsProperty.Tables[0].Rows[i]["PropertyID"]) == PropertyID)
                {
                    row = dsProperty.Tables[0].Rows[i];
                    break;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Access Permissions
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                else
                {
                    Response.Redirect("~/Login.aspx", true);
                    return;
                }
                if (_objGroupPermission.UPLOADPROPERTYIMAGE == false)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Upload Property Image", "PumaMessage('" + Msg + "', 'Upload Property Image');", true);
                    return;
                }
                #endregion

                if (!IsPostBack)
                {                   
                    Session["PlayerId"] = null;
                    BindProperty();
                    SearchProperty();
                    imgProperty.Attributes.Add("Enable", "false");
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Disable", "DisableUploadButton();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Upload Mobile Property Image", ex.Message);
            }
            lblMessage.Text = "";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            byte[] image = null;
            if (Session["UploadedHostImage"] != null)
            {
                image = File.ReadAllBytes(Convert.ToString(Session["UploadedHostImage"]));

                long propertyId = Convert.ToInt64(lstProperty.SelectedValue);
                var objPropertyImage = new PropertyImage();
                objPropertyImage.PropertyId = propertyId;
                objPropertyImage.PropImage = image;
                objPropertyImage.CreatedBy = _objSessionInfo.LoginName;
                objPropertyImage.UpdatedBy = _objSessionInfo.LoginName;

                PropertyManager propManager = new PropertyManager();
                long saved = propManager.InsertPropertyImage(objPropertyImage);
                if (saved > 0)
                {
                    lblMessage.Text = "Property Image Uploaded";
                    LoadPropertyImageData(Convert.ToInt64(lstProperty.SelectedValue));
                    if (Session["UploadedHostImage"] != null)
                    {
                        File.Delete(Convert.ToString(Session["UploadedHostImage"]));
                        Session["UploadedHostImage"] = null;
                    }
                }
                else
                    lblMessage.Text = "Property Image Uploading Failed.";
            }
            else if (Convert.ToBoolean(ViewState["IsAlreadyExist"]))
            {
                lblMessage.Text = "Property Image Uploaded";
            }
            else
            {
                lblMessage.Text = "Property Image cannot be blank.";
            }
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            SearchProperty();
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Disable", "DisableUploadButton();", true);
        }

        protected void lstProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayProperty(Convert.ToInt64(lstProperty.SelectedValue));
            btnSave.Visible = true;
            imgProperty.Attributes.Add("Enable", "true");

            LoadPropertyImageData(Convert.ToInt64(lstProperty.SelectedValue));
            if (Session["UploadedHostImage"] != null)
            {
                File.Delete(Convert.ToString(Session["UploadedHostImage"]));
                Session["UploadedHostImage"] = null;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstProperty.SelectedIndex = -1;

            btnSave.Visible = false;
            imgProperty.Attributes.Add("Enable", "false");
            imgProperty.Attributes.Add("src", "");
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Disable", "DisableUploadButton();", true);
        }
    }
}