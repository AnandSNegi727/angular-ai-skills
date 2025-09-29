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
using BUSINESS.Manager;
using System.Net;
using System.Web;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageCampaignDocument : BasePage
    {
        #region Private Variables

        private GroupPermissionInfo _groupPermission = null;
        private SessionInfo _objSessionInfo;
        // readonly EventManagementDal _objDal = new EventManagementDal();
        private readonly CampaignManagementManager _manager = new CampaignManagementManager();
        // readonly NewMasterEvent _objEntity = new NewMasterEvent();
        public long CampaignId
        {
            get { return (long)ViewState["CampaignId"]; }
            set { ViewState["CampaignId"] = value; }
        }

        public string Mode
        {
            get { return (string)ViewState["mode"]; }
            set { ViewState["mode"] = value; }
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

        public string ImgPhotoURL
        {
            get { return (string)ViewState["ImgPhotoURL"]; }
            set { ViewState["ImgPhotoURL"] = value; }
        }
        public FileUpload FileUploadImage
        {
            get { return Session["FileUploadImage"] != null ? (FileUpload)Session["FileUploadImage"] : new FileUpload(); }
            set { Session["FileUploadImage"] = value; }
        }
        public string UploadImageURL
        {
            get { return (string)ViewState["UploadImageURL"]; }
            set { ViewState["UploadImageURL"] = value; }
        }
        public long ImageTypeId
        {
            get { return (long)ViewState["ImageTypeId"]; }
            set { ViewState["ImageTypeId"] = value; }
        }
        #endregion
        string[] ImageExtensions = { ".DOC", ".JPG", ".JPEG", ".DOCX", ".CSV", ".TXT", ".PDF" };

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
            if (this.ValidatePageOnInitialization("CAMPAIGNDOCUMENTVIEW,CAMPAIGNDOCUMENTEDIT", "Campaign Document Details", ref _objSessionInfo, ref _groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    CampaignId = 0;
                    if (Request.QueryString["Campid"] != null)
                    {
                        CampaignId = Convert.ToInt64(Request.QueryString["Campid"]);
                    }
                    if (Request.QueryString["mode"] != null)
                    {
                        Mode = Convert.ToString(Request.QueryString["mode"]);
                    }
                    hdnActiveFilter.Value = ActiveFilter.Active.ToString();
                    ApplyListBoxFilter();
                }
            }
            lblPhotoErrorMsg.Text = string.Empty;
            ShowUploadedImage();

        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #region Filter Criteria
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdnActiveFilter.Value = string.Empty;

            if (ddlStatus.SelectedValue.Equals(ActiveFilter.Active.ToString()))
            {
                hdnActiveFilter.Value = ActiveFilter.Active.ToString();
            }
            else if (ddlStatus.SelectedValue.Equals(ActiveFilter.Inactive.ToString()))
            {
                hdnActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            else
            {
                hdnActiveFilter.Value = ActiveFilter.All.ToString();
            }
            ApplyListBoxFilter();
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
                if (hdnActiveFilter.Value == ActiveFilter.Active.ToString())
                {
                    active = true;
                    ddlStatus.SelectedValue = ActiveFilter.Active.ToString();
                }
                else if (hdnActiveFilter.Value == ActiveFilter.Inactive.ToString())
                {
                    active = false;
                    ddlStatus.SelectedValue = ActiveFilter.Inactive.ToString();
                }
                else if (hdnActiveFilter.Value == ActiveFilter.All.ToString())
                {
                    active = null;
                    ddlStatus.SelectedValue = ActiveFilter.All.ToString();
                }
                List<CampaignDocuments> campaignDocuments = new List<CampaignDocuments>();
                CampaignDocuments objCampaignDocument = new CampaignDocuments();
                objCampaignDocument.CampaignID = CampaignId;
                objCampaignDocument.Active = active;

                long? DocumentTypeID = null;
                DocumentTypeID = GetCampaignDocumentType("Document");
                if (DocumentTypeID != null && DocumentTypeID > 0)
                    objCampaignDocument.DocumentTypeID = DocumentTypeID;

                campaignDocuments = _manager.GetCampaignDocuments(objCampaignDocument);
                if (campaignDocuments.Count > 0)
                    if (txtFilter.Text != "")
                        campaignDocuments = campaignDocuments.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                lstType.DataSource = campaignDocuments;
                lstType.DataTextField = "Name";
                lstType.DataValueField = "ID";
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
                string base64String = Convert.ToBase64String(ImgPhoto, 0, ImgPhoto.Length);
                ImagePreview.ImageUrl = "data:image/png;base64," + base64String;
                ImagePreview.Visible = true;
            }
            else if (ImgPhotoURL != null)
            {
                ImagePreview.ImageUrl = ImgPhotoURL;
                ImagePreview.Visible = true;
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
            WebClient req = new WebClient();
            try
            {
                if ((PhotoId > 0) && (ImgPhotoURL != null) && (!flUpload.HasFile))
                {
                    HttpResponse response = HttpContext.Current.Response;
                    response.Clear();
                    response.ClearContent();
                    response.ClearHeaders();
                    response.Buffer = true;
                    response.AddHeader("Content-Disposition", "attachment;filename=\"" + Server.MapPath(ImgPhotoURL) + "\"");
                    byte[] data = req.DownloadData(Server.MapPath(ImgPhotoURL));
                    response.BinaryWrite(data);
                    Response.Flush();
                    Response.SuppressContent = true;
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    if (!ValidatePhotoType())
                    {
                        FileUploadImage = flUpload;
                        var dt = DateTime.Now.Ticks.ToString();
                        string objPath = string.Empty;
                        string objImageExt = Path.GetExtension(flUpload.PostedFile.FileName).ToUpper();
                        objPath = "~/Uploads/Campaign/Document/" + dt + objImageExt;
                        flUpload.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Document/") + dt + objImageExt);
                        UploadImageURL = objPath;
                        HttpResponse response = HttpContext.Current.Response;
                        response.Clear();
                        response.ClearContent();
                        response.ClearHeaders();
                        response.Buffer = true;
                        response.AddHeader("Content-Disposition", "attachment;filename=\"" + Server.MapPath(UploadImageURL) + "\"");
                        byte[] data = req.DownloadData(Server.MapPath(UploadImageURL));
                        response.BinaryWrite(data);
                        Response.Flush();
                        Response.SuppressContent = true;
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOpenFile_Click", "EVTManageEventsEdit", ex.Message);
            }
            finally
            {
                req.Dispose();
            }
        }
        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<CampaignDocuments> campaignDocuments = new List<CampaignDocuments>();
                CampaignDocuments objCampaignDocument = new CampaignDocuments();
                objCampaignDocument.CampaignID = CampaignId;
                objCampaignDocument.ID = Convert.ToInt64(lstType.SelectedValue);

                long? DocumentTypeID = null;
                DocumentTypeID = GetCampaignDocumentType("Document");
                if (DocumentTypeID != null && DocumentTypeID > 0)
                    objCampaignDocument.DocumentTypeID = DocumentTypeID;

                campaignDocuments = _manager.GetCampaignDocuments(objCampaignDocument);
                if (campaignDocuments.Count > 0)
                    PopulatePhotoDetails(campaignDocuments.First());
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
                bool result = false;
                if (!ValidatePhotosControls())
                {
                    lblPhotoErrorMsg.Visible = false;
                    if (PhotoId > 0)
                    {
                        if (FileUploadImage != null && UploadImageURL != null)
                        {
                            result = CampaignDocumentsUpdate(CampaignId, FileUploadImage, UploadImageURL);
                        }
                        else
                        {
                            result = CampaignDocumentsUpdate(CampaignId, flUpload);
                        }
                        if (result)
                        {
                            ApplyListBoxFilter();
                            lblPhotoErrorMsg.Text = "Campaign Document updated successfully.";
                            lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Green;
                            lblPhotoErrorMsg.Visible = true;
                        }
                        else
                        {
                            lblPhotoErrorMsg.Text = "Campaign document could not be updated. Please try again later.";
                            lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Red;
                            lblPhotoErrorMsg.Visible = true;
                        }
                    }
                    else
                    {
                        if (FileUploadImage != null && UploadImageURL != null)
                        {
                            result = CampaignDocumentsInsert(CampaignId, FileUploadImage, UploadImageURL);
                        }
                        else
                        {
                            result = CampaignDocumentsInsert(CampaignId, flUpload);
                        }
                        if (result)
                        {
                            ApplyListBoxFilter();
                            lblPhotoErrorMsg.Text = "Campaign Document added successfully.";
                            lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Green;
                            lblPhotoErrorMsg.Visible = true;
                        }
                        else
                        {
                            lblPhotoErrorMsg.Text = "Campaign document could not be saved. Please try again later.";
                            lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Red;
                            lblPhotoErrorMsg.Visible = true;
                        }
                    }
                    ClearControls();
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
                Response.Redirect("ManageCampaignEdit.aspx?Campid=" + Convert.ToString(CampaignId) + "&mode=" + Mode, false);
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
                message += "Document File is";
                res = true;
                lblPhotoErrorMsg.Text = message + "  Required";
                lblPhotoErrorMsg.Visible = true;
            }
            //if (!flUpload.HasFile && ImagePreview.ImageUrl == "")
            //{
            //    if (message.Length > 0)
            //    {
            //        message = message.Replace("Name is", "Name and ");
            //    }
            //    message += " Document File";
            //    res = true;
            //    lblPhotoErrorMsg.Text = message + "  Required";
            //    lblPhotoErrorMsg.Visible = true;
            //}
            if (flUpload.HasFile)
            {
                string objImageExt = Path.GetExtension(flUpload.PostedFile.FileName).ToUpper();
                string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                string type = selectedExt != null ? "Image" : "Document";
                if (selectedExt == null)
                {
                    res = true;
                    lblPhotoErrorMsg.Text = "Invalid Document File";
                    lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Red;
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
                message += " Document File is";
                res = true;
                lblPhotoErrorMsg.Text = message + "  Required";
                lblPhotoErrorMsg.Visible = true;
            }
            if (flUpload.HasFile)
            {
                string objImageExt = Path.GetExtension(flUpload.PostedFile.FileName).ToUpper();
                string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                string type = selectedExt != null ? "Image" : "Document";
                if (selectedExt == null)
                {
                    res = true;
                    lblPhotoErrorMsg.Text = "Invalid Document File";
                    lblPhotoErrorMsg.ForeColor = System.Drawing.Color.Red;
                    lblPhotoErrorMsg.Visible = true;
                }
            }
            //message.TrimEnd(',');

            return res;
        }

        private void PopulatePhotoDetails(CampaignDocuments campaignPhoto)
        {
            string CheckExtension = String.Empty;
            txtName.Text = campaignPhoto.Name;
            txtDescription.Text = campaignPhoto.Description;
            //string base64String = Convert.ToBase64String(campaignPhoto.PhotoImage, 0, campaignPhoto.PhotoImage.Length);
            CheckExtension = System.IO.Path.GetExtension(campaignPhoto.DocumentLocation);
            if (CheckExtension.ToUpper() == ".JPG" || CheckExtension.ToUpper() == ".JPEG")
            {
                ImagePreview.ImageUrl = campaignPhoto.DocumentLocation; //"data:image/png;base64," + base64String;
                ImagePreview.Visible = true;
                ImagePreview.Width = 210;
                ImagePreview.Height = 140;
            }
            else
            {
                ImagePreview.Width = 130;
                ImagePreview.Height = 130;
                if (CheckExtension.ToUpper() == ".DOC" || CheckExtension.ToUpper() == ".DOCX")
                {
                    ImagePreview.ImageUrl = "~/Images/FileIcon/word.png";
                    ImagePreview.Visible = true;
                }
                else if (CheckExtension.ToUpper() == ".PDF")
                {
                    ImagePreview.ImageUrl = "~/Images/FileIcon/pdf.jpg";
                    ImagePreview.Visible = true;
                }
                else if (CheckExtension.ToUpper() == ".TXT")
                {
                    ImagePreview.ImageUrl = "~/Images/FileIcon/txt.jpg";
                    ImagePreview.Visible = true;
                }
                else if (CheckExtension.ToUpper() == ".CSV" || CheckExtension.ToUpper() == ".XLS" || CheckExtension.ToUpper() == ".XLSX")
                {
                    ImagePreview.ImageUrl = "~/Images/FileIcon/excel.png";
                    ImagePreview.Visible = true;
                }
                else
                    ImagePreview.Visible = false;
            }
            chkActive.Checked = Convert.ToBoolean(campaignPhoto.Active);
            hdnPhotoId.Value = campaignPhoto.ID.ToString();
            PhotoId = Convert.ToInt64(campaignPhoto.ID);
            hdnFileName.Value = campaignPhoto.DocumentLocation.ToString();
            ImgPhotoURL = campaignPhoto.DocumentLocation;
            lblfileName.Text = WebUtility.HtmlEncode(txtName.Text);
            ImageTypeId = Convert.ToInt64(campaignPhoto.DocumentTypeID);

        }
        private void ClearControls()
        {
            txtName.Text = "";
            chkActive.Checked = false;
            txtDescription.Text = "";
            flUpload = null;
            ImagePreview.ImageUrl = "";
            ImgPhoto = null;
            ImgPhotoURL = null;
            lblfileName.Text = string.Empty;
            PhotoId = 0;
            ImageTypeId = 0;
            FileUploadImage = null;
            UploadImageURL = null;
        }
        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            txtDescription.Enabled = isControlEnabled;
            if (flUpload != null) { flUpload.Enabled = isControlEnabled; }
            btnOpenFile.Enabled = isControlEnabled;
            ImagePreview.Enabled = isControlEnabled;
            if (_groupPermission.CAMPAIGNDOCUMENTEDIT)
            {
                btnPhotoSave.Enabled = isControlEnabled;
            }
            else
            {
                btnPhotoSave.Enabled = false;
            }
        }

        public long? GetCampaignDocumentType(string ImageType)
        {
            long? DocumentTypeID = null;
            CampaignDocumentType objCampaignDocumentType = new CampaignDocumentType();
            objCampaignDocumentType.Name = ImageType;

            List<CampaignDocumentType> objCampaignDocumentTypeList = _manager.GetCampaignDocumentType(objCampaignDocumentType);

            if (objCampaignDocumentTypeList != null)
            {
                DocumentTypeID = Convert.ToInt64(objCampaignDocumentTypeList[0].ID);
            }
            return DocumentTypeID;
        }
        public bool CampaignDocumentsInsert(long Campaign_ID, FileUpload UploaderFile, string objPath = "")
        {
            long result2 = 0;
            try
            {
                if (UploaderFile.HasFile)
                {
                    string objImageExt = Path.GetExtension(UploaderFile.PostedFile.FileName).ToUpper();
                    string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                    string type = "Document";

                    long? DocumentTypeID = null;
                    DocumentTypeID = GetCampaignDocumentType(type);
                    if (objPath == "")
                    {
                        var dt = DateTime.Now.Ticks.ToString();
                        if (type == "Image")
                        {
                            string path = Server.MapPath("~/Uploads/Campaign/Images/");
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            objPath = "~/Uploads/Campaign/Images/" + dt + objImageExt;
                            UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Images/") + dt + objImageExt);
                        }
                        else if (type == "Document")
                        {
                            string path = Server.MapPath("~/Uploads/Campaign/Document/");
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            objPath = "~/Uploads/Campaign/Document/" + dt + objImageExt;
                            UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Document/") + dt + objImageExt);
                        }
                    }


                    byte[] fileData = null;
                    using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                    {
                        fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                    }
                    CampaignDocuments objCampaignDocuments = new CampaignDocuments();
                    objCampaignDocuments.CampaignID = Campaign_ID;
                    objCampaignDocuments.DocumentTypeID = DocumentTypeID;
                    objCampaignDocuments.DocumentLocation = objPath;
                    objCampaignDocuments.Name = txtName.Text;
                    objCampaignDocuments.Description = txtDescription.Text;
                    objCampaignDocuments.Active = Convert.ToBoolean(chkActive.Checked);
                    objCampaignDocuments.CreatedBy = _objSessionInfo.LoginName;
                    objCampaignDocuments.CreatedDate = DateTime.Now;
                    objCampaignDocuments.MimeType = objImageExt.Replace(".", "");
                    objCampaignDocuments.Document = fileData;
                    result2 = _manager.InsertCampaignDocuments(objCampaignDocuments);

                    if (UploaderFile.ID == "flUpload")
                    {
                        flUpload = null;
                        FileUploadImage = null;
                        UploadImageURL = null;
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CampaignDocumentsInsert", "ManageCampaignEdit", ex.Message);
            }
            return result2 > 0 ? true : false;
        }

        public bool CampaignDocumentsUpdate(long Campaign_ID, FileUpload UploaderFile, string objPath = "")
        {
            long result2 = 0;
            try
            {
                CampaignDocuments objCampaignDocuments = new CampaignDocuments();
                objCampaignDocuments.ID = PhotoId;
                objCampaignDocuments.CampaignID = Campaign_ID;
                objCampaignDocuments.Name = txtName.Text;
                objCampaignDocuments.Description = txtDescription.Text;
                objCampaignDocuments.Active = Convert.ToBoolean(chkActive.Checked);
                objCampaignDocuments.UpdatedBy = _objSessionInfo.LoginName;
                objCampaignDocuments.UpdatedDate = DateTime.Now;

                if (UploaderFile.HasFile)
                {
                    string objImageExt = Path.GetExtension(UploaderFile.PostedFile.FileName).ToUpper();
                    string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
                    string type = "Document";
                    long? DocumentTypeID = null;
                    DocumentTypeID = GetCampaignDocumentType(type);
                    if (objPath == "")
                    {
                        var dt = DateTime.Now.Ticks.ToString();
                        if (type == "Image")
                        {
                            objPath = "~/Uploads/Campaign/Images/" + dt + objImageExt;
                            UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Images/") + dt + objImageExt);
                        }
                        else if (type == "Document")
                        {
                            objPath = "~/Uploads/Campaign/Document/" + dt + objImageExt;
                            UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Document/") + dt + objImageExt);
                        }
                    }

                    byte[] fileData = null;
                    using (var binaryReader = new BinaryReader(Request.Files[0].InputStream))
                    {
                        fileData = binaryReader.ReadBytes(Request.Files[0].ContentLength);
                    }

                    objCampaignDocuments.MimeType = objImageExt.Replace(".", "");
                    objCampaignDocuments.Document = fileData;
                    objCampaignDocuments.DocumentTypeID = DocumentTypeID;
                    objCampaignDocuments.DocumentLocation = objPath;
                    result2 = _manager.UpdateCampaignDocuments(objCampaignDocuments);

                    if (UploaderFile.ID == "flUpload")
                    {
                        flUpload = null;
                        FileUploadImage = null;
                        UploadImageURL = null;
                    }
                }
                else
                {
                    objCampaignDocuments.DocumentTypeID = ImageTypeId;
                    objCampaignDocuments.DocumentLocation = ImgPhotoURL;
                    result2 = _manager.UpdateCampaignDocuments(objCampaignDocuments);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CampaignDocumentsUpdate", "ManageCampaignEdit", ex.Message);
            }
            return result2 > 0 ? true : false;
        }

        #endregion

    }
}