using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Xml;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using System.Text;
using System.IO;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Authentication;
using System.Configuration;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardVoucherPrint : System.Web.UI.Page
    {
        #region Variables, Properties & Objects

        private DataSet dsVoucherTemplate = new DataSet();
        private StringBuilder strHTMLValue = new StringBuilder();
        private AwardsEventDAL _dal = new AwardsEventDAL();
        private ErrorLoggerManager objErrorLogger = new ErrorLoggerManager();

        #endregion

        #region Page

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if(Request.QueryString["voucherId"]!=null && Request.QueryString["prizeRedemptionDetailId"]!=null)
                    GenerateTemplateWithData(Convert.ToInt64(Request.QueryString["voucherId"]), Convert.ToInt64(Request.QueryString["prizeRedemptionDetailId"]));
            }
        }

        #endregion

        #region Custom Methods

        /// <summary>
        /// Generate Template based on Template Type
        /// </summary>
        /// <param name="voucherId"></param>
        /// <param name="prizeRedemptionDetailId"></param>
        protected void GenerateTemplateWithData(long voucherId, long prizeRedemptionDetailId)
        {
            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            //Get Voucher Template and Data in Dataset
            List<PrizePrintVoucher> _dsTemplateDataList = _dal.GetPrintTemplateData(prizeRedemptionDetailId);
            dsVoucherTemplate = _dal.GetPrintTemplates(voucherId);
            string strParsedTemplate = string.Empty;
            string output = string.Empty;
            try
            {
                //Generate the HTML from XML
                if (dsVoucherTemplate.Tables[0].Rows.Count > 0 && _dsTemplateDataList != null)
                {
                    strHTMLValue.Length = 0;
                    foreach (PrizePrintVoucher _dsTemplateData in _dsTemplateDataList)
                    {
                        #region TemplateType=PHTML
                        if (dsVoucherTemplate.Tables[0].Rows[0]["TemplateType"].ToString() == "HTML")
                        {
                            var properties = typeof (PrizePrintVoucher).GetProperties();
                            strParsedTemplate = dsVoucherTemplate.Tables[0].Rows[0]["Template"].ToString();
                                foreach (PropertyInfo _prop in properties)
                                {
                                    strParsedTemplate = strParsedTemplate.Replace("{" + _prop.Name + "}",
                                        Convert.ToString(_prop.GetValue(_dsTemplateData, null)));                                    
                                }
                            output=output+strParsedTemplate.ToString();                                   
                        }
                        else if(dsVoucherTemplate.Tables[0].Rows[0]["TemplateType"].ToString() == "XML")
                        {

                            PrintRedeemPrize(voucherId, prizeRedemptionDetailId);
                        }
                        #endregion
                    }
                    divPrint.InnerHtml = output;
                }
            }
            catch (Exception)
            {

            }
        }

        public void PrintRedeemPrize(long voucherId, long prizeRedemptionDetailId)
        {
            string universalPlayerID = Session["str_RedeemUniversalPlayerID"].ToString();
            hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings["HALOCoreCnnString"].ConnectionString);
            string prntTemplate = universalPlayerID + "$" + voucherId.ToString() + "$" + prizeRedemptionDetailId.ToString();
            string script = "printAwardRedeemPrize('" + prntTemplate + "');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "PrintRedeemPrize", script, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prnTemplete"></param>
        /// <returns></returns>
        private string CreateXml(PrintTemplate prnTemplete)
        {
            // Open the XML file
            XmlDocument xmlDocContinents = new XmlDocument();
            XmlElement root = xmlDocContinents.CreateElement("PrintTemplate");
            XmlElement PrintSettings = xmlDocContinents.CreateElement("PrintSettings");
            XmlElement Orientation = xmlDocContinents.CreateElement("Orientation");
            Orientation.InnerText = prnTemplete.Settings.Orientation.ToString();
            PrintSettings.AppendChild(Orientation);
            XmlElement DataList = xmlDocContinents.CreateElement("DataList");
            #region PrintData
            foreach (PrintData pd in prnTemplete.PrintData)
            {

                XmlElement elmNewData = xmlDocContinents.CreateElement("Data");
                elmNewData.SetAttribute("X", pd.X.ToString());
                elmNewData.SetAttribute("Y", pd.Y.ToString());
                elmNewData.SetAttribute("Font", pd.Font.ToString());
                elmNewData.SetAttribute("Size", pd.Size.ToString());
                elmNewData.SetAttribute("Bold", pd.Bold.ToString());
                elmNewData.SetAttribute("Italics", pd.Italics.ToString());
                elmNewData.SetAttribute("ColorName", pd.ColorName.ToString());
                elmNewData.SetAttribute("Type", "Database");
                elmNewData.SetAttribute("DataItem", pd.DataItem.ToString());
                elmNewData.SetAttribute("Text", pd.Text.ToString());

                DataList.AppendChild(elmNewData);
            }
            #endregion
            root.AppendChild(PrintSettings);
            root.AppendChild(DataList);
            string strXML = "";
            if (xmlDocContinents != null)
            {
                strXML = "<PrintTemplate>" + root.InnerXml.ToString() + "</PrintTemplate>";
            }
            return strXML;
        }
        #endregion
    }
}
