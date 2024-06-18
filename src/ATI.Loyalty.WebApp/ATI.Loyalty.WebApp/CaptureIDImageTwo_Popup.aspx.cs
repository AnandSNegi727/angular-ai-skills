using System;
using System.Web;
using System.Web.UI;
using System.Text;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using System.IO;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;
namespace ATI.Loyalty.WebApp
{
    public partial class CaptureIDImageTwo_Popup : BasePage
    {
        #region Member declaration

        PrintCardManager objPrintCardManager = new PrintCardManager();
        string CreatedBy = string.Empty;


        long PlayerId = 0;


        int result = 0;

        bool flag = false;
        #endregion

        #region Variables
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("FNCAPTUREIDIMAGE", "CAPTURE ID IMAGE", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (!IsPostBack)
                {
                    try
                    {
                        // Ipaddress = GetIP();
                        if (Session["PlayerId"] != null)
                        {
                            PropertyPlayManager ObjMgr = new PropertyPlayManager();
                            StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                            long playerID = Convert.ToInt64(Session["PlayerId"]);
                            GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (!objSessionInfo.GlobalPrivilege)
                            {
                                if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, objGroupPermission.FNCAPTUREIDIMAGE.ToString()))
                                {
                                    lblStatus.Text = "User Not Authorized Due to Player Property Relationship.";
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                                    return;
                                }
                            }

                            PlayerId = Convert.ToInt64(Session["PlayerId"]);
                            Session["PlayerId"] = PlayerId;
                            try
                            {
                                flag = ShowTheFile(PlayerId);

                                if (flag)
                                {
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowMain();", true);
                                }

                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog("Page_Load", "CaptureIDImage_Popup", ex.Message);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "CaptureIDImage_Popup", ex.Message);
                    }

                }
            }
        }

        protected void Imbtnuploadpicture_Click(object sender, EventArgs e)
        {
            try
            {
                if (FileUpload1.PostedFile != null &&
                FileUpload1.PostedFile.FileName != "")
                {
                    byte[] PlayerImage = new byte[0];
                    byte[] IDImage = new byte
                                  [FileUpload1.PostedFile.ContentLength];
                    HttpPostedFile uploadedImage = FileUpload1.PostedFile;
                    uploadedImage.InputStream.Read
                       (IDImage, 0, (int)FileUpload1.PostedFile.ContentLength);

                    Session["sessionBytes"] = IDImage;
                    ImageShow.ImageUrl = "~/Imagehandler.aspx";//ImageHandler.ashx";
                    int len = uploadedImage.ContentLength;
                    string strFilename = Path.GetFileName(uploadedImage.FileName);
                    if (len > 0)
                    {
                        try
                        {
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "doTimer", "doTimer();", true);
                            result = ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), PlayerImage, IDImage);
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
                        }
                    }
                    if (result > 0)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
            }



        }

        protected void ImgIdSave_Click(object sender, EventArgs e)
        {
            ImageShow.ImageUrl = "";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ScanCard", "ScanCard();", true);

            //if (FileUpload1.PostedFile != null &&
            //FileUpload1.PostedFile.FileName != "")
            //{
            //    byte[] PlayerImage = new byte[0];
            //    byte[] imageSize = new byte
            //                  [FileUpload1.PostedFile.ContentLength];
            //    HttpPostedFile uploadedImage = FileUpload1.PostedFile;
            //    uploadedImage.InputStream.Read
            //       (imageSize, 0, (int)FileUpload1.PostedFile.ContentLength);

            //    Session["sessionBytes"] = imageSize;
            //    ImageShow.ImageUrl = "~/ImageHandler.ashx";
            //    int len = uploadedImage.ContentLength;
            //    string strFilename = Path.GetFileName(uploadedImage.FileName);
            //    if (len > 0)
            //    {
            //        try
            //        {
            //            result = ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), PlayerImage, imageSize);
            //        }
            //        catch (Exception ex)
            //        {
            //            ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
            //        }
            //    }
            //    if (result > 0)
            //    {
            //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
            //    }

            //}



        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        #region ShowTheFile
        /// <summary>
        /// Show existing image
        /// </summary>
        /// <param name="PlayerID"></param>
        protected bool ShowTheFile(long PlayerID)
        {
            try
            {

                byte[] objArray = null;
                objArray = ImageUploadDAL.getImagefromDatabase(PlayerID, "I");

                if (objArray != null)
                {
                    Session["sessionBytes"] = objArray;
                    ErrorLoggerDAL.ErrorLog("ShowTheFile", "CaptureIDImageTwo_Popup", objArray.Length.ToString());
                    flag = true;
                    ImageShow.ImageUrl = "~/Imagehandler.aspx"; //ImageHandler.ashx";
                    Response.Clear();
                    //Session["sessionBytes"] = null;
                }


            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
            }
            return flag;


        }

        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);
        }

        protected void lnkScanImageSave_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] PlayerImage;
                byte[] StrIDImage;
                if (hdnimageval.Value != null && hdnimageval.Value != "")
                {

                    //byte[] imageSize = (new WebClient()).DownloadData(ImgScanId.Src);
                    if (hdnimageval.Value != "")
                    {
                        try
                        {
                            //byte[] decodedByteArray = Convert.FromBase64String(Encoding.ASCII.GetString(incomingByteArray)); 
                            //byte[] decodedByteArray = Convert.FromBase64String(hdnimageval.Value);
                            PlayerImage = new byte[0];
                            System.Drawing.Image img = Base64StringToImage(hdnimageval.Value);
                            ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "Converted Base64 to Image");
                            StrIDImage = imageToByteArray(img);
                            ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "Converted Image to ByteArray completed");
                            if (StrIDImage.Length > 0)
                            {
                                ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "ByteArray length is greater than 0");
                            }
                            result = ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), PlayerImage, StrIDImage);
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", ex.Message);
                        }
                    }
                }
                if (hdnfaceImageval.Value != null && hdnfaceImageval.Value != "")
                {
                    //byte[] imageSize = (new WebClient()).DownloadData(ImgScanId.Src);
                    if (hdnfaceImageval.Value != "")
                    {
                        try
                        {
                            //byte[] decodedByteArray = Convert.FromBase64String(Encoding.ASCII.GetString(incomingByteArray)); 
                            //byte[] decodedByteArray = Convert.FromBase64String(hdnimageval.Value);
                            StrIDImage = new byte[0];
                            System.Drawing.Image img = Base64StringToImage(hdnfaceImageval.Value);
                            //ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "Converted Base64 to Image");
                            PlayerImage = imageToByteArray(img);
                            //ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "Converted Image to ByteArray completed");
                            //if (StrIDImage.Length > 0)
                            //{
                            //    ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", "ByteArray length is greater than 0");
                            //}
                            result = ImageUploadDAL.ImageToDatabase(Convert.ToInt64(Session["PlayerId"]), PlayerImage, StrIDImage);
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkScanImageSave_Click", "CaptureIDImageTwo_Popup", ex.Message);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ShowImage", "ShowImage();", true);
        }

        private System.Drawing.Image Base64StringToImage(string base64ImageString)
        {
            byte[] b;
            b = Convert.FromBase64String(base64ImageString);
            Stream ms = new System.IO.MemoryStream(b);
            System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
            return img;
        }
        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }



        #endregion

    }
}
