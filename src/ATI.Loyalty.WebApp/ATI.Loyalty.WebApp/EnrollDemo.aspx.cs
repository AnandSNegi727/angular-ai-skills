using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.External.DataMagine.DataMagine;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Authentication;

namespace ATI.Loyalty.WebApp
{
    public partial class EnrollDemo : System.Web.UI.Page
    {
        private const string AUTHENTICATION_KEY = "halo1";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Session["Signature"] = null;
                hidData.Value = "";
                var imgData = EnrollDAL.getSignaturefromDatabase(Convert.ToInt64(Session["PlayerId"]));
                if (imgData == null)
                {
                    imgSignature.ImageUrl = "~/Images/blank.png";
                }
                else
                {
                    Session["sessionBytes"] = imgData;
                    imgSignature.ImageUrl = "~/Imagehandler.aspx";
                }

                hidkey.Value = Cryptography.EncryptString("data source=10.0.1.239;initial catalog=HaloCoreDB;user id=haadmin;password=House.adv10;");
                hidplayer.Value = Convert.ToString(Session["str_UniversalPlayerID"]);

            }
            else
            {
                if (Session["Signature"] != null)
                {
                    imgSignature.ImageUrl = Session["Signature"] as string;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (hidData.Value != "")
            {
                Session["Signature"] = hidData.Value;
                if (Session["Signature"] != null)
                {
                    var base64Position = hidData.Value.IndexOf("base64");
                    if (base64Position == -1) return;

                    var imageData = hidData.Value.Substring(base64Position + 7);

                    byte[] sigData = System.Convert.FromBase64String(imageData);

                    if (sigData.Length > 0)
                    {
                        try
                        {
                            var result = EnrollDAL.SignatureToDatabase(Convert.ToInt64(Session["PlayerId"]), sigData, "System");
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog("btnSave_Click", "EnrollPlayer", ex.Message);
                        }
                    }
                    imgSignature.ImageUrl = Session["Signature"] as string;
                }
            }
        }

        protected void btnAddPatron_Click(object sender, EventArgs e)
        {
            Response.Redirect("ATI.Loyalty.Assist:Add / Update Patron - Add Patron||");
            //ClientScript.RegisterStartupScript(this.Page.GetType(), "", "window.open('ATI.Loyalty.Assist:Add / Update Patron - Add Patron||','');", true);
        }

        protected void btnShowWebCam_Click(object sender, EventArgs e)
        {
            DMServiceSoapClient client = new DMServiceSoapClient();
            DoSearchAndGetDocumentDataCriteria req = new DoSearchAndGetDocumentDataCriteria()
            {
                UserID = "Loyalty",
                Password = AUTHENTICATION_KEY,
                PSWEncryptionTag = -1,
                SegmentNo = -1,
                SoFarSegment = 0,
                ViewName = "PATRON_FILES",
                IndexArray = new Index[] { new Index() { IndexName="PATRON#", IndexValue = "55555", EncryptionTag = 0 }, 
                                           new Index() { IndexName="DOCUMENT_TYPE", IndexValue = "WEBCAM", EncryptionTag = 0 } },
                OneOnly = false
            };
            var res = client.DoSearchAndGetDocumentData(req);
            if (res != null)
            {
                Session["sessionBytes"] = res.DocumentData;
                imgWebCam.ImageUrl = "~/Imagehandler.aspx";
            }
        }

        protected void btnShowDL_Click(object sender, EventArgs e)
        {
            DMServiceSoapClient client = new DMServiceSoapClient();
            DoSearchCriteria req = new DoSearchCriteria()
            {
                UserID = "Loyalty",
                Password = AUTHENTICATION_KEY,
                PSWEncryptionTag = -1,
                SegmentNo = -1,
                SoFarSegment = 0,
                ViewName = "PATRON_FILES",
                IndexArray = new Index[] { new Index() { IndexName="PATRON#", IndexValue = "55555", EncryptionTag = 0 }, 
                                           new Index() { IndexName="DOCUMENT_TYPE", IndexValue = "IDENTIFICATION", EncryptionTag = 0 } },
                OneOnly = false
            };
            var res = client.DoSearch(req);
            if (res != null)
            {
                var last = res.DocumentList.Last();
                GetConvertedDocumentDataCriteria req1 = new GetConvertedDocumentDataCriteria()
                {
                    UserID = "Loyalty",
                    Password = AUTHENTICATION_KEY,
                    PSWEncryptionTag = -1,
                    DocumentInfo = last,
                    ImageConvert = new ImageConvertStr() { Format = "png", Width = 200, Crop = 0 }
                };
                var res1 = client.GetConvertedDocumentData(req1);
                if (res1 != null)
                {
                    Session["sessionBytes"] = res1.DocumentDataList[0].DocumentData;
                    imgWebCam.ImageUrl = "~/Imagehandler.aspx";
                }
            }
        }

    }
}