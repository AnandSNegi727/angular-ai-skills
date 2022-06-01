using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Text;
using System.IO;
namespace ATI.Loyalty.WebApp
{
    public partial class PrintCompIssued : System.Web.UI.Page
    {
        DataSet dsFormData = new DataSet();
        DataSet dsCompIssueDetails = null;
        StringBuilder strHTMLValue = new StringBuilder();
        ErrorLoggerManager objErrorLogger = new ErrorLoggerManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void PrintCompSlip(string FormId)
        {
            try
            {
                if (Request.QueryString["CompDetailID"] != null)
                {
                     dsCompIssueDetails = CompDAL.GetCompIssueDetails(Convert.ToInt64(Request.QueryString["CompDetailID"].ToString()));
                }
           
                if (Request.QueryString["FormID"] != null)
                {
                    dsFormData = FormDAL.GetFormTemplate(Convert.ToInt64(Request.QueryString["FormID"].ToString()));
                }
                //else
                //{
                //    dsFormData = CompManager.GetFormByDefault();
                //}

                //Format the XML String to HTML
                if (dsFormData.Tables[0].Rows.Count > 0 && dsCompIssueDetails.Tables[0].Rows.Count >0 )
                {
                    DataSet dsInputXML = new DataSet();
                    dsInputXML.ReadXml(new StringReader(dsFormData.Tables[0].Rows[0]["FormXML"].ToString()));

                    if (dsInputXML.Tables.Count > 0)
                    {
                        strHTMLValue.Length = 0;

                        strHTMLValue.Append("<table>");

                        //Header
                        if (dsInputXML.Tables["Header"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td colspan='2' style='font:" + dsInputXML.Tables["Header"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Header"].Rows[0]["Size"].ToString() + ";font-weight:" + dsInputXML.Tables["Header"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Header"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Header"].Rows[0]["Line"].ToString() + "</td>");
                            strHTMLValue.Append("</tr>");
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td></td>");
                            strHTMLValue.Append("</tr>");

                        }
                        //Date
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["SerialNumber"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["SerialNumber"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["SerialNumber"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //Time
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerUniversalID"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["PlayerUniversalID"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["PlayerUniversalID"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //UserId
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerFirstName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["PlayerFirstName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["PlayerFirstName"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //UserGroup
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["PlayerLastName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["PlayerLastName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["PlayerLastName"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompItem
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerFirstName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["IssuerFirstName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["IssuerFirstName"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompDescription
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerLastName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["IssuerLastName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["IssuerLastname"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompAmount
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["IssuerEmployeeID"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["IssuerEmployeeID"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + NumberFormatterUtil.CurrencySymbol() + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["EmployeeId"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompAuthorizer
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerFirstName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["AuthorizerFirstName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["AuthorizerFirstName"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompApprover
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerLastName"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["AuthorizerLastName"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["AuthorizerLastName"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //IGTCompId
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerEmployeeID"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["AuthorizerEmployeeID"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["AuthorizerEmployeeID"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompSiteID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Outlet"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Outlet"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["Outlet"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompBucket
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompItem"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompItem"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["CompItem"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //PlayerIDs
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Covers"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Covers"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["Covers"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //PlayerFirstName
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["Quantity"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Quantity"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["Quantity"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //PlayerLastName
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompAmount"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompAmount"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["CompAmount"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //PlayerTier
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompType"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompType"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["CompType"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //CompReferenceNumber
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompNumber"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompNumber"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["CompNumber"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }
                        //IGTIssuanceID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["AuthorizerCode"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["AuthorizerCode"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["AuthorizerCode"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }

                        //IGTIssuanceID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompIssueDate"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompIssueDate"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToDateTime(dsCompIssueDetails.Tables[0].Rows[0]["CompIssueDate"]).ToShortDateString() + "</td>");
                            strHTMLValue.Append("</tr>");
                        }

                        //IGTIssuanceID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompStartDate"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompStartDate"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToDateTime(dsCompIssueDetails.Tables[0].Rows[0]["CompStartDate"]).ToShortDateString() + "</td>");
                            strHTMLValue.Append("</tr>");
                        }

                        //IGTIssuanceID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompExpirationDate"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompExpirationDate"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToDateTime(dsCompIssueDetails.Tables[0].Rows[0]["CompExpirationDate"]).ToShortDateString() + "</td>");
                            strHTMLValue.Append("</tr>");
                        }

                        //IGTIssuanceID
                        if (dsInputXML.Tables["Body"] != null && dsInputXML.Tables["CompLimitAmount"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["CompLimitAmount"].Rows[0]["Label"].ToString() + "</td>");
                            strHTMLValue.Append("<td style='font:" + dsInputXML.Tables["Body"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Body"].Rows[0]["Size"].ToString() + "px;font-weight:" + dsInputXML.Tables["Body"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Body"].Rows[0]["align"].ToString() + "'>" + Convert.ToString(dsCompIssueDetails.Tables[0].Rows[0]["CompLimitAmount"]) + "</td>");
                            strHTMLValue.Append("</tr>");
                        }

                        //Footer
                        if (dsInputXML.Tables["Footer"] != null && dsInputXML.Tables["Line"] != null)
                        {
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td colspan='2' style='font:" + dsInputXML.Tables["Footer"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Footer"].Rows[0]["Size"].ToString() + ";font-weight:" + dsInputXML.Tables["Footer"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Footer"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Line"].Rows[0][0].ToString() + "</td>");
                            strHTMLValue.Append("</tr>");
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td colspan='2' style='font:" + dsInputXML.Tables["Footer"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Footer"].Rows[0]["Size"].ToString() + ";font-weight:" + dsInputXML.Tables["Footer"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Footer"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Line"].Rows[1][0].ToString() + "</td>");
                            strHTMLValue.Append("</tr>");
                            strHTMLValue.Append("<tr>");
                            strHTMLValue.Append("<td colspan='2' style='font:" + dsInputXML.Tables["Footer"].Rows[0]["Font"].ToString() + ";size:" + dsInputXML.Tables["Footer"].Rows[0]["Size"].ToString() + ";font-weight:" + dsInputXML.Tables["Footer"].Rows[0]["Style"].ToString() + ";' align='" + dsInputXML.Tables["Footer"].Rows[0]["align"].ToString() + "'>" + dsInputXML.Tables["Line"].Rows[2][0].ToString() + "</td>");
                            strHTMLValue.Append("</tr>");
                        }


                        strHTMLValue.Append("</table>");

                        divPrint.InnerHtml = strHTMLValue.ToString();

                        Page.ClientScript.RegisterStartupScript(this.GetType(), "PRINT", "<script language='javascript'>printPartOfPage('divPrint');</script>");
                    }

                }
            }
            catch (Exception)
            {
                //objErrorLogger.ErrorLog(string.Empty, "MLife Web App", "CompIssued", "PrintCompslip", string.Empty, ex.Message, ex.StackTrace.ToString());

            }

        }
    }
}
