using System;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Manager;
using System.IO;
using ATI.Loyalty.WebApp.CommonBase;
using System.Web.UI.WebControls;
using System.Web;
using ATI.Loyalty.WebApp.App_Constants;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class UploadTierImages : BasePage
    {

        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;

        #region PUBLIC DECLARATIONS
        TierInfoManager _tierInfoManager;
        TierConfigManager objTierConfigManager = new TierConfigManager();
        #endregion

        private void BindTier()
        {
            try
            {
                DataSet dsTier = new DataSet();
                dsTier = objTierConfigManager.GetTierConfigSliceDetals();
                if (dsTier.Tables.Count > 0)
                {
                    if (dsTier.Tables[0].Rows.Count > 0)
                    {
                        ViewState["TierDataset"] = dsTier;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "Upload Tier Images", ex.ToString());
            }
        }

        private void LoadTierImageData(long TierID)
        {
            _tierInfoManager = new TierInfoManager();
            string base64String = "~/Images/NoImageFound.png";
            TierImageInfo tierImageInfo = _tierInfoManager.GetTierImageInfoByTierID(TierID);

            if (tierImageInfo != null)
            {
                if (tierImageInfo.BigImage != null)
                {
                    //Create Base64String from MemoryStream
                    //Remember to add data:image/jpeg;base64
                    base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(tierImageInfo.BigImage));
                }
                else if (!string.IsNullOrEmpty(tierImageInfo.DefaultImagePath) && File.Exists(Server.MapPath(tierImageInfo.DefaultImagePath)))
                {
                    //here we'll get the relative path from DB
                    Byte[] defaultImagebytes = File.ReadAllBytes(Server.MapPath(tierImageInfo.DefaultImagePath));
                    base64String = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(defaultImagebytes));
                }
            }
            //Add attribute "src" to asp:image control and assign base64String as its value

            imgTier.Attributes.Add("src", base64String);
        }

        private void SearchTier()
        {
            DataSet dsTier = new DataSet();

            try
            {
                dsTier = objTierConfigManager.GetTierConfigSliceDetals();

                if (dsTier.Tables.Count > 0 && dsTier.Tables[0].Rows.Count > 0)
                {
                    DataSet dsFilteredTier = new DataSet();
                    DataTable dtFilteredTable = new DataTable();

                    DataColumn dc1 = new DataColumn("TierID", typeof(long));
                    dtFilteredTable.Columns.Add(dc1);

                    DataColumn dc2 = new DataColumn("TierName", typeof(string));
                    dtFilteredTable.Columns.Add(dc2);

                    string search = txtFilter.Text.Trim().ToLower();

                    //Copy the dataset but omit entries that don't have the filter criteria.
                    foreach (DataRow row in dsTier.Tables[0].Rows)
                    {
                        if (row["TierName"].ToString().ToLower().Contains(search))
                        {
                            DataRow newRow = dtFilteredTable.NewRow();
                            newRow["TierID"] = row["TierID"];
                            newRow["TierName"] = row["TierName"];
                            dtFilteredTable.Rows.Add(newRow);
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
                        lblMessage.Text = Localize("NoTiersFound");

                    }
                }
                else
                {
                    //No tiers returned.
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ConfigurationTierSlice", ex.ToString());
            }


            btnSave.Visible = false;

        }

        private void DisplayTier(long TierID)
        {

            DataSet dsTier = (DataSet)ViewState["TierDataset"];

            //Search for the given tier ID.
            DataRow row = null;
            for (int i = 0; i < dsTier.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt64(dsTier.Tables[0].Rows[i]["TierID"]) == TierID)
                {
                    row = dsTier.Tables[0].Rows[i];
                    break;
                }
            }


        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("MOB_UPLOADMOBILEIMAGES", "Upload Tier Images", ref objSessionInfo, ref groupPermission, CommonPopup))
                {

                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        BindTier();
                        SearchTier();
                        imgTier.Attributes.Add("Enable", "false");
                        imgTier.ImageUrl = "~/Images/NoImageFound.png";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Upload Tier Images", ex.ToString());
            }
            lblMessage.Text = "";
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            byte[] image = null;
            if (Session["UploadedHostImage"] != null)
            {
                image = File.ReadAllBytes(Convert.ToString(Session["UploadedHostImage"]));

                long tierID = Convert.ToInt64(lstTier.SelectedValue);
                TierImageInfo objTierImageInfo = new TierImageInfo();
                objTierImageInfo.TierID = tierID;
                objTierImageInfo.BigImage = image;
                objTierImageInfo.SmallImage = image;
                objTierImageInfo.CreatedBy = objSessionInfo.LoginName;
                objTierImageInfo.UpdatedBy = objSessionInfo.LoginName;

                _tierInfoManager = new TierInfoManager();
                long saved = _tierInfoManager.InsertTierImageInfo(objTierImageInfo);
                if (saved > 0)
                {
                    lblMessage.Text = Localize("TierImageUploaded");
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    LoadTierImageData(Convert.ToInt64(lstTier.SelectedValue));
                }
                else
                    lblMessage.Text = Localize("TierImageUploadingFailed");

                if (Session["UploadedHostImage"] != null)
                {
                    File.Delete(Convert.ToString(Session["UploadedHostImage"]));
                }
                Session["UploadedHostImage"] = null;
            }
            else
            {
                lblMessage.Text = Localize("TierImageBlank");
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayTier(Convert.ToInt64(lstTier.SelectedValue));
            btnSave.Visible = true;
            imgTier.Attributes.Add("Enable", "true");

            LoadTierImageData(Convert.ToInt64(lstTier.SelectedValue));
            txtFilter.Text = string.Empty;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTier.SelectedIndex = -1;

            btnSave.Visible = false;
            imgTier.Attributes.Add("Enable", "false");
            imgTier.Attributes.Add("src", "");
        }

        protected void btnTab_Click(object sender, EventArgs e)
        {
            btnTierImg.RemoveCssClass("active");
            btnCardArt.RemoveCssClass("active");
            dvTab.Attributes.Remove("class");

            var linkId = ((LinkButton)sender).ID;

            switch (linkId)
            {
                case "btnTierImg":
                    btnTierImg.AddCssClass("active");
                    pnlTierImage.Visible = true;
                    pnlfltrBox.Visible = true;
                    pnlCardArtImage.Visible = false;
                    btnCancel.Visible = true;
                    dvTab.Attributes.Add("class", "col-9");
                    break;
                case "btnCardArt":
                    btnCardArt.AddCssClass("active");
                    pnlTierImage.Visible = false;
                    pnlfltrBox.Visible = false;
                    pnlCardArtImage.Visible = true;
                    dvTab.Attributes.Add("class", "col-12");
                    btnCancel.Visible = false;
                    SetImagePathToCardArt();
                    break;
            }
        }


        protected void btnSaveCardArt_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;

                if (fleupldCardArt.HasFile && fleupldCardArt.PostedFile != null && !string.IsNullOrEmpty(fleupldCardArt.PostedFile.FileName))
                {
                    string fileName = fleupldCardArt.FileName;
                    string ext = Path.GetExtension(this.fleupldCardArt.PostedFile.FileName).ToUpper();

                    string strFilePath = DateTime.Now.ToString("yyyyMMdd") + fileName;

                    if (fileName.Equals(AppConstants.DefaultImageName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        lblMessage.Text = "(Default.png) name image already exist.Please rename and try again.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    if (ext != ".JPG" && ext != ".PNG" && ext != ".JPEG")
                    {
                        lblMessage.Text = "Please choose only .jpg, .png, and .jpeg image types.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    //Create Directory if not exist
                    if (!Directory.Exists(Server.MapPath(AppConstants.CardArtImagePath)))
                    {
                        Directory.CreateDirectory(Server.MapPath(AppConstants.CardArtImagePath));
                    }
                    string finalPath = AppConstants.CardArtImagePath + strFilePath;

                    //Delete Existing Image
                    foreach (var files in Directory.GetFiles(Server.MapPath(AppConstants.CardArtImagePath)))
                    {
                        FileInfo info = new FileInfo(files);
                        fileName = Path.GetFileName(info.FullName);
                        if (!fileName.Equals(AppConstants.DefaultImageName, StringComparison.InvariantCultureIgnoreCase))
                        {
                            info.Delete();
                        }
                        //DirectoryInfo directory = new DirectoryInfo(Server.MapPath(AppConstants.CardArtImagePath));
                        //directory.EnumerateFiles().ToList().ForEach(f => f.Delete());
                    }

                    fleupldCardArt.SaveAs(Server.MapPath(finalPath));

                    SetImagePathToCardArt(strFilePath);

                    Response.Redirect($"UploadTierImages.aspx?Child=195");
                }
                else
                {
                    lblMessage.Text = "No file exist, Please browse and upload.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Card Art uploading failed, Contact IT.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog("btnSaveCardArt_Click", "UploadTierImages.aspx", ex.Message);
            }
        }

        private void SetImagePathToCardArt(string fileName = "")
        {
            try
            {
                //Create Directory if not exist
                if (!Directory.Exists(Server.MapPath(AppConstants.CardArtImagePath)))
                {
                    Directory.CreateDirectory(Server.MapPath(AppConstants.CardArtImagePath));
                }

                if (string.IsNullOrEmpty(fileName))
                {
                    var imageFilePath = Server.MapPath(AppConstants.CardArtImagePath);

                    //Get All files from folder and read
                    var filesInfolder = Directory.GetFiles(imageFilePath);

                    //when images are more than default 
                    if (filesInfolder.Length > 1)
                    {
                        fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => !(new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
                    }
                    else
                    {
                        btnSaveCardArt.Visible = true;
                        btnDeleteCardArt.Visible = false;
                        imgCardArt.ImageUrl = "~/Images/NoImageFound.png";
                    }

                }
                if (!string.IsNullOrEmpty(fileName))
                {
                    byte[] imageArray = System.IO.File.ReadAllBytes(Server.MapPath($"{AppConstants.CardArtImagePath}{ fileName}"));
                    string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                    imgCardArt.ImageUrl = "data:image/jpeg;base64," + base64ImageRepresentation;
                    btnSaveCardArt.Visible = false;
                    btnDeleteCardArt.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnDeleteCardArt_Click(object sender, EventArgs e)
        {
            try
            {
                string path = AppConstants.CardArtImagePath;

                if (Directory.Exists(Server.MapPath(path)))
                {
                    //Delete Existing Image
                    foreach (var files in Directory.GetFiles(Server.MapPath(path)))
                    {
                        FileInfo info = new FileInfo(files);
                        if (!Path.GetFileName(info.FullName).Equals(AppConstants.DefaultImageName, StringComparison.InvariantCultureIgnoreCase))
                        {
                            info.Delete();
                        }
                    }
                    Response.Redirect($"UploadTierImages.aspx?Child=195");
                }
                else
                {
                    lblMessage.Text = "No file exist to remove.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
    }
}