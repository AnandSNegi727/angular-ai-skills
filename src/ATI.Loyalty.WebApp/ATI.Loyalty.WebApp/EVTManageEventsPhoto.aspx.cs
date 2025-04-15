using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System.Text;
using Infragistics.Web.UI.GridControls;
using System.IO;
using System.Collections.Generic;
using System.Net;

namespace ATI.Loyalty.WebApp
{
    public partial class EVTManageEventsPhoto : System.Web.UI.Page
    {
        #region Private Variables

        private GroupPermissionInfo _groupPermission = null;
        private SessionInfo _objSessionInfo;
        readonly EventManagementDal _objDal = new EventManagementDal();
        readonly NewMasterEvent _objEntity = new NewMasterEvent();
        public long MasterEventId
        {
            get { return (long)ViewState["MasterEventId"]; }
            set { ViewState["MasterEventId"] = value; }
        }

        public long PhotoId
        {
            get
            {
                if (ViewState["PhotoId"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["PhotoId"])))
                    return (long)ViewState["PhotoId"];
                else
                    return 0;
            }
            set { ViewState["PhotoId"] = value; }
        }

        public DataSet DsEventSchedule
        {
            get { return ViewState["dsEventSchedule"] != null ? (DataSet)ViewState["dsEventSchedule"] : new DataSet(); }
            set { ViewState["dsEventSchedule"] = value; }
        }

        public byte[] ImgPhoto
        {
            get { return (byte[])ViewState["ImgPhoto"]; }
            set { ViewState["ImgPhoto"] = value; }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (Session["GROUPPERMISSIONS"] != null)
                _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (_groupPermission == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                MasterEventId = 0;
                if (Request.QueryString["MasterEventId"] != null)
                {
                    MasterEventId = Convert.ToInt64(Request.QueryString["MasterEventId"]);
                }
                ApplyListBoxFilter();
            }
            lblPhotoErrorMsg.Text = string.Empty;
            ShowUploadedImage();

        }
        #region Filter Criteria
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                lblPhotoErrorMsg.Text = "";
                bool? active = null;
                if (ddlStatus.SelectedItem.Text == ActiveFilter.Active.ToString())
                {
                    active = true;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.Inactive.ToString())
                {
                    active = false;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.All.ToString())
                {
                    active = null;
                }
                List<EVTEventPhoto> objPhotoList = new List<EVTEventPhoto>();
                objPhotoList = _objDal.GetEventPhoto(eventMasterId: MasterEventId, active: active, eventPhotoId: null);
                if (txtFilter.Text!="")
                    objPhotoList = objPhotoList.FindAll(x => x.PhotoName.ToLower().Contains(txtFilter.Text.ToLower()));
                lstType.DataSource = objPhotoList;
                lstType.DataTextField = "PhotoName";
                lstType.DataValueField = "EventPhotoID";
                lstType.DataBind();
                ClearControls();
                EnableDisableControls(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyListBoxFilter", "ManageCampaignEdit", ex.Message);
            }
        }
         private void ShowUploadedImage()
         {
             if (ImgPhoto != null)
             {
                 //ImagePreview.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(ImgPhoto, 0, ImgPhoto.Length);
                 string base64String = Convert.ToBase64String(ImgPhoto, 0, ImgPhoto.Length);
                 ImagePreview.ImageUrl = "data:image/png;base64," + base64String;
                 ImagePreview.Visible = true;
                 //if (hdnFileName.Value != "") 
                 //{
                 //   // flUpload.FileName.text = hdnFileName.Value;
                 //    flUpload.Attributes.Add("FileName", hdnFileName.Value); 
                 //}
             }
         }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EVTManageEvents.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ManageCampaignEdit", ex.Message);
            }
        }

        protected void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                if ((PhotoId > 0) && (ImgPhoto != null) && (!flUpload.HasFile))
                {
                    imgOpenFile.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(ImgPhoto, 0, ImgPhoto.Length);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventPhotoPopUp", "LaunchEventPhotoPopUp('Open File');", true);
                    updPnlEventPhotoPopup.Update();

                }
                else
                {
                    if (!ValidatePhotoType())
                    {
                        System.IO.Stream fs = flUpload.PostedFile.InputStream;
                        System.IO.BinaryReader br = new System.IO.BinaryReader(fs);
                        Byte[] bytes = br.ReadBytes((Int32)fs.Length);
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        imgOpenFile.ImageUrl = "data:image/png;base64," + base64String;
                        imgOpenFile.Visible = true;
                        byte[] input = flUpload.FileBytes;
                        hdnFileName.Value = flUpload.PostedFile.FileName;
                        ImgPhoto = input;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventPhotoPopUp", "LaunchEventPhotoPopUp('" + flUpload.FileName + "');", true);
                        updPnlEventPhotoPopup.Update();
                    }
                }             
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOpenFile_Click", "EVTManageEventsEdit", ex.Message);
            }
        }
        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var photos = _objDal.GetEventPhoto(eventMasterId: MasterEventId, active: null, eventPhotoId: Convert.ToInt64(lstType.SelectedValue));
                if (photos.Count > 0)
                    PopulateEventPhotoDetails(photos.First());
                EnableDisableControls(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstType_SelectedIndexChanged", "ManageCampaignEdit", ex.Message);
            }
        }

        protected void btnAddPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControls();
                EnableDisableControls(true);
                chkActive.Checked = true;
                lstType.SelectedIndex = -1;
                if (string.IsNullOrEmpty(txtName.Text))
                {
                    hdnPhotoId.Value = "0";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddPhoto_Click", "ManageCampaignEdit", ex.Message);
            }
        }
        protected void btnPhotoSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidatePhotosControls())
                {
                    lblPhotoErrorMsg.Visible = false;
                    var photo = new EVTEventPhoto
                    {
                        PhotoName = txtName.Text,
                        PhotoDescription = txtDescription.Text,
                        Active = chkActive.Checked
                    };

                    // Create a byte array to hold the contents of the file.
                    byte[] input = flUpload.FileBytes;
                    photo.PhotoImage = input;
                    photo.FileName = flUpload.PostedFile.FileName;
                    photo.MasterEventId = MasterEventId;
                    photo.UpdatedBy = photo.CreatedBy = _objSessionInfo.LoginName;
                    photo.CreatedDate = photo.UpdatedDate = DateTime.Now;
                    if (!string.IsNullOrEmpty(hdnPhotoId.Value))
                    {
                        photo.EventPhotoId = Convert.ToInt64(hdnPhotoId.Value);
                    }
                    if (!flUpload.HasFile && ImgPhoto != null)
                        photo.PhotoImage = ImgPhoto;

                    if (!flUpload.HasFile && hdnFileName.Value != null)
                        photo.FileName = hdnFileName.Value;


                    bool result = _objDal.InsertEventPhoto(photo);
                    if (result)
                    {
                        //    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Event Photo saved successfully.',0);", true);
                        //else
                        //    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Event Photo not saved. Please try again later.',0);", true);

                        ApplyListBoxFilter();
                        lblPhotoErrorMsg.Text = "Photo added successfully.";
                        lblPhotoErrorMsg.Visible = true;
                    }
                    else 
                    {
                        lblPhotoErrorMsg.Text = "Event Photo not saved. Please try again later.";
                        lblPhotoErrorMsg.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPhotoSave_Click", "ManageCampaignEdit", ex.Message);
            }
        }
        protected void btnPhotoCancel_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControls();
                EnableDisableControls(false);
                Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + Convert.ToString(MasterEventId), false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPhotoCancel_Click", "EVTManageEventsEdit", ex.Message);
            }
        }
        public bool ValidatePhotosControls()
        {
            bool res = false;
            string message = string.Empty;
            lblPhotoErrorMsg.Text = "";
            if (string.IsNullOrEmpty(txtName.Text))
            {
                message = "Name is";
                res = true;
                lblPhotoErrorMsg.Text = message + "  Required";
                lblPhotoErrorMsg.Visible = true;
            }
            if (!flUpload.HasFile && ImagePreview.ImageUrl == "")
            {
                if (message.Length > 0)
                {
                    message = message.Replace("Name is", "Name and ");
                }
                message += " Image File";
                res = true;
                lblPhotoErrorMsg.Text = message + "  Required";
                lblPhotoErrorMsg.Visible = true;
            }
            if (flUpload.HasFile)
            {
                string[] ImageExtensions = { ".ANI", ".BMP", ".TIFF", ".TGA", ".RAS", ".PSD", ".PPM", ".PNG", ".PGM", ".PCT", ".PCX", ".PCD", ".PBM", ".MAC", ".JPG", ".JPEG", ".JPE", ".JBG", ".IMG", ".GIF", ".FAX", ".CAL", ".ICO" };
                string objImageExt = Path.GetExtension(flUpload.PostedFile.FileName).ToUpper();
                string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                string type = selectedExt != null ? "Image" : "Document";
                if ((selectedExt == null) || (type != "Image")) 
                {
                    res = true;
                    lblPhotoErrorMsg.Text = "Invalid Image File";
                    lblPhotoErrorMsg.Visible = true;
                }
            }
            //message.TrimEnd(',');
            
            return res;
        }

        public bool ValidatePhotoType() 
        {
            bool res = false;
            string message = string.Empty;
            lblPhotoErrorMsg.Text = "";
            if (!flUpload.HasFile && ImagePreview.ImageUrl == "")
            {
                if (message.Length > 0)
                {
                    message = message.Replace("Name is", "Name and ");
                }
                message += " Image File";
                res = true;
                lblPhotoErrorMsg.Text = message + "  Required";
                lblPhotoErrorMsg.Visible = true;
            }
            if (flUpload.HasFile)
            {
                string[] ImageExtensions = { ".ANI", ".BMP", ".TIFF", ".TGA", ".RAS", ".PSD", ".PPM", ".PNG", ".PGM", ".PCT", ".PCX", ".PCD", ".PBM", ".MAC", ".JPG", ".JPEG", ".JPE", ".JBG", ".IMG", ".GIF", ".FAX", ".CAL", ".ICO" };
                string objImageExt = Path.GetExtension(flUpload.PostedFile.FileName).ToUpper();
                string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                string type = selectedExt != null ? "Image" : "Document";
                if ((selectedExt == null) || (type != "Image"))
                {
                    res = true;
                    lblPhotoErrorMsg.Text = "Invalid Image File";
                    lblPhotoErrorMsg.Visible = true;
                }
            }
            //message.TrimEnd(',');

            return res;
        }

        private void PopulateEventPhotoDetails(EVTEventPhoto eventPhoto)
        {
            txtName.Text = eventPhoto.PhotoName;
            txtDescription.Text = eventPhoto.PhotoDescription;
            string base64String = Convert.ToBase64String(eventPhoto.PhotoImage, 0, eventPhoto.PhotoImage.Length);
            ImagePreview.ImageUrl = "data:image/png;base64," + base64String;
            ImagePreview.Visible = true;
            chkActive.Checked = eventPhoto.Active;
            hdnPhotoId.Value = eventPhoto.EventPhotoId.ToString();
            PhotoId =Convert.ToInt64(eventPhoto.EventPhotoId);
            hdnFileName.Value = eventPhoto.FileName.ToString();
            ImgPhoto = eventPhoto.PhotoImage;
            lblfileName.Text = WebUtility.HtmlEncode(txtName.Text);

        }
        private void ClearControls()
        {
            txtName.Text = "";
            chkActive.Checked = false;
            txtDescription.Text = "";
            flUpload.Attributes.Clear();
            ImagePreview.ImageUrl = "";
            ImgPhoto = null;
            lblfileName.Text = string.Empty;
        }
        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            txtDescription.Enabled = isControlEnabled;
            flUpload.Enabled = isControlEnabled;
            btnOpenFile.Enabled = isControlEnabled;
            btnPhotoCancel.Enabled = isControlEnabled;
            ImagePreview.Enabled = isControlEnabled;
            if (_groupPermission.EBM_EVENTPHOTOSTABEDIT)
            {
                btnPhotoSave.Enabled = isControlEnabled;
            }
            else
            {
                btnPhotoSave.Enabled = false;
            }
        }

        #endregion

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }
    }
}