using System;
using System.Web;
using System.Web.UI;
using System.Text;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using ATI.Loyalty.WebApp.Entity;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class CaptureIDImage_Popup : BasePage
    {
        #region Member declaration

        PrintCardManager objPrintCardManager = new PrintCardManager();
        string CreatedBy = string.Empty;

        string Ipaddress = string.Empty;
        long PlayerId = 0;
        string printerUsed = string.Empty;
        int result = 0;
        string strImageName = string.Empty;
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

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("FNCAPTUREPLRIMAGE", "Capture Player Image", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    // Ipaddress = GetIP();
                    if (Request.QueryString["PlayerId"] != null)
                    {
                        PropertyPlayManager ObjMgr = new PropertyPlayManager();
                        try
                        {
                            StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                            long playerID = Convert.ToInt64(Session["PlayerId"]);
                            string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
                            hidEnrollID.Value = str_UniversalPlayerID.Substring(0, 2) + " " + str_UniversalPlayerID.Substring(2);
                            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (!objSessionInfo.GlobalPrivilege)
                            {
                                if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, "TierPromotion-Demotion"))
                                {
                                    lblStatus.Text = "User Not Authorized Due to Player Property Relationship.";
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                                    return;
                                }
                            }

                            PlayerId = Convert.ToInt64(Request.QueryString["PlayerId"]);
                            Session["PlayerId"] = PlayerId;

                            flag = ShowTheFile(PlayerId);
                            Response.Clear();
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
                if (!IsSecureConnection())
                {
                    httpErrorMessage.Visible = true;
                    dvTakehaedshot.Style.Add("pointer-events", "none");
                }
            }
        }

        #endregion

        #region Image Upload
        /// <summary>
        /// Upload button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Imbtnuploadpicture_Click(object sender, EventArgs e)
        {
            try
            {
                errorMsg.Text = string.Empty;
                var linkId = ((Button)sender).ID;
                if (linkId.Equals("Imbtnuploadpicture", StringComparison.InvariantCultureIgnoreCase))
                {
                    hdnField.Value = string.Empty;
                }
                if ((FileUpload1.PostedFile != null && !string.IsNullOrEmpty(FileUpload1.PostedFile.FileName))
                     || !string.IsNullOrEmpty(hdnField.Value))
                {
                    PlayerId = Convert.ToInt64(Session["PlayerId"]);
                    if (!string.IsNullOrEmpty(hdnField.Value) && hdnField.Value.Length > 0)
                    {
                        byte[] IdImageBytes = new byte[0];
                        byte[] CapturedPlyerImageBytes = System.Convert.FromBase64String(hdnField.Value);
                        result = ImageUploadDAL.ImageToDatabase(PlayerId, CapturedPlyerImageBytes, IdImageBytes);
                        if (result > 0)
                        {
                            ShowTheFile(PlayerId);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowReplace();", true);
                        }
                    }
                    else
                    {
                        string ext = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName).ToUpper();

                        if (ext != ".JPG" && ext != ".PNG" && ext != ".JPEG" && ext != ".BMP" && ext != ".TIFF" && ext != ".TIF")
                        {
                            errorMsg.Text = "Please choose only .jpg, .png, .bmp, .tiff/.tif and .jpeg image types.";
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CaptureIDImage", "ShowUpload();", true);
                            return;
                        }

                        byte[] IdImage = new byte[0];
                        byte[] imageSize = new byte[FileUpload1.PostedFile.ContentLength];

                        HttpPostedFile uploadedImage = FileUpload1.PostedFile;
                        uploadedImage.InputStream.Read(imageSize, 0, (int)FileUpload1.PostedFile.ContentLength);
                        //ImageShow.ImageUrl = uploadedImage.FileName;
                        Session["PlayerBytes"] = imageSize;
                        ImageShow.ImageUrl = ImageShow.ImageUrl == "~/PlayerImageHandle.aspx" ? "~/PlayerImageHandle.ashx" : "~/PlayerImageHandle.aspx";
                        //ImageShow.ImageUrl = "~/PlayerImageHandle.aspx"; // "~/PlayerImageHandle.ashx";
                        int len = uploadedImage.ContentLength;
                        string strFilename = Path.GetFileName(uploadedImage.FileName);
                        if (len > 0)
                        {
                            result = ImageUploadDAL.ImageToDatabase(PlayerId, imageSize, IdImage);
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
            }
        }
        #endregion

        #region ShowTheFile
        /// <summary>
        /// Show existing image
        /// </summary>
        /// <param name="PlayerID"></param>
        protected bool ShowTheFile(long PlayerID)
        {
            try
            {

                //// Define SQL select statement
                //string SQL = "SELECT top (1) Image FROM UC_X_Patronimages where Patronid ="
                //            + PlayerID.ToString()+"order by Patronimageid desc";
                //// Create Connection object

                //SqlConnection dbConn = new SqlConnection();
                //dbConn.ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();

                //// Create Command Object
                //SqlCommand dbComm = new SqlCommand(SQL, dbConn);
                //// Open Connection
                //dbConn.Open();
                //// Execute command and receive DataReader
                //SqlDataReader dbRead = dbComm.ExecuteReader();
                //// Read row
                //dbRead.Read();
                //if (dbRead.HasRows)
                //{
                //    Session["sessionBytes"] = (byte[])dbRead["Image"];
                //    flag = true;
                //    ImageShow.ImageUrl = "~/ImageHandler.ashx";
                //}
                //else
                //{
                //    flag = false;
                //}
                //// Close database connection
                //dbConn.Close();

                byte[] objArray = null;
                objArray = ImageUploadDAL.getImagefromDatabase(PlayerID, "P");

                if (objArray != null)
                {
                    Session["PlayerBytes"] = null;
                    Session["PlayerBytes"] = objArray;
                    ErrorLoggerDAL.ErrorLog("ShowTheFile", "CaptureIDImage_Popup", objArray.Length.ToString());
                    flag = true;
                    ImageShow.ImageUrl = "~/PlayerImageHandle.ashx";  //"~/PlayerImageHandle.aspx";  //"~/PlayerImageHandle.ashx";

                    ResizrImage(objArray);
                }
                //else
                //{
                //    ImageShow.ImageUrl = 
                //}


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Imbtnuploadpicture_Click", "CaptureIDImage_Popup", ex.Message);
            }
            return flag;


        }

        #endregion

        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);
        }

        protected void lnkUpload_Click(object sender, EventArgs e)
        {

        }

        void ResizrImage(byte[] byteArrayIn)
        {
            try
            {
                using (System.Drawing.Image img = byteArrayToImage(byteArrayIn))
                {
                    int sourceWidth = img.Width;
                    int sourceHeight = img.Height;
                    int thumbHeight, thumbWidth = 0;
                    decimal ratio = decimal.Divide(sourceHeight, sourceWidth);
                    if (sourceHeight > 600 || sourceWidth > 800)
                    {
                        if (ratio >= 1) // Image is higher than it is wide.
                        {
                            thumbHeight = 800;
                            thumbWidth = Convert.ToInt32(decimal.Divide(sourceWidth, sourceHeight) * thumbHeight);
                        }
                        else // Image is wider than it is high.
                        {
                            thumbWidth = 600;
                            thumbHeight = Convert.ToInt32(decimal.Divide(sourceHeight, sourceWidth) * thumbWidth);
                        }

                        using (Bitmap bMap = new Bitmap(thumbWidth, thumbHeight))
                        {
                            Graphics gr = Graphics.FromImage(bMap);

                            gr.SmoothingMode = SmoothingMode.HighQuality;
                            gr.CompositingQuality = CompositingQuality.HighQuality;
                            gr.InterpolationMode = InterpolationMode.High;

                            Rectangle rectDestination = new Rectangle(0, 0, thumbWidth, thumbHeight);

                            gr.DrawImage(img, rectDestination, 0, 0, sourceWidth, sourceHeight, GraphicsUnit.Pixel);
                            //~/Images/placeholderPicture.png
                            bMap.Save(HttpContext.Current.Server.MapPath("~/Images/ZommImages/" + Convert.ToString(Session.LCID) + "Photo.png"));
                            //bMap.Save(HttpContext.Current.Server.MapPath("~/Images/ZommImages/IMg1.png"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResizrImage", "CaptureIDImage_Popup", ex.Message);
            }
        }

        public System.Drawing.Image byteArrayToImage(byte[] byteArrayIn)
        {

            MemoryStream ms = new MemoryStream(byteArrayIn);
            System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms);
            return returnImage;
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Method is used to provide if client is connected to secure connection Or Not
        /// </summary>
        /// <returns></returns>

        private bool IsSecureConnection()
        {
            //checking with two type secure mode, load balancer ssl and c# default property 
            //when web application is on multiple servers and behind a load balancer that doesn’t forward SSL. In these circumstances the certificate is installed on the load balancer and the traffic between it and the servers is HTTP, but if the ‘HTTP_X_FORWARDED_PROTO’ header is included
            var loadbalancerReceivedSSLRequest = string.Equals(Request.Headers["X-Forwarded-Proto"], "https", StringComparison.OrdinalIgnoreCase);
            bool isSecureConnectionLoadBalanced = String.Equals(Request.ServerVariables["HTTP_X_FORWARDED_PROTO"], "https", StringComparison.OrdinalIgnoreCase);
            
            return (HttpContext.Current.Request.IsSecureConnection || loadbalancerReceivedSSLRequest || isSecureConnectionLoadBalanced);
        }
    }
}
