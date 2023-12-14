using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Net;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Serializer;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Common.Data.BackendAPIHelper;
using System.Configuration;
using ATI.Loyalty.Common.Bus;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Models.Messages.Request;
using Ati.Buckets.Models.TVParameters;
using BUSINESS.Manager;
using System.Collections.Generic;
using System.Globalization;
using PlayerInfo = ATI.Loyalty.WebApp.Entity.PlayerInfo;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Class ReportViewer.
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ReportViewer : BasePage
    {
        /// <summary>
        /// The report name
        /// </summary>
        private long ReportName;

        /// <summary>
        /// From date
        /// </summary>
        private string FromDate = string.Empty;

        /// <summary>
		/// Transaction date
		/// </summary>
		private string TransactionFrom = string.Empty;

        /// <summary>
        /// The property identifier
        /// </summary>
        private string PropertyId = string.Empty;

        /// <summary>
        /// To date
        /// </summary>
        private string ToDate = string.Empty;

        /// <summary>
        /// To date
        /// </summary>
        private string TransactionTo = string.Empty;

        /// <summary>
        /// The universal player identifier
        /// </summary>
        private string UniversalPlayerId = string.Empty;
        private string BucketViewIDSel = string.Empty;
        private string PlayerId = string.Empty;

        private string BucketViewIDs = string.Empty;
        private string EGMID = string.Empty;
        private string TransactionIDs = string.Empty;
        private string Status = string.Empty;
        private string AccountStatus = string.Empty;
        private string MobileAccountStatus = string.Empty;
        private string CreatedBy = string.Empty;
        private string PrizeName = string.Empty;
        private string UserName = string.Empty;
        private string ADGroupListIDs = string.Empty;
        private string BucketIDsExceptPromo = string.Empty;
        private string BucketIDs = string.Empty;
        private string TZ = string.Empty;
        private string CUL = string.Empty;
        private string StatusIDs = string.Empty;
        private string BucketIDExpiry = string.Empty;
        private string UploadFileName = string.Empty;
        private string HostName = string.Empty;
        private string LoginOutcome = string.Empty;
        private string ForeignPropertyID = string.Empty;
        private string CurrentTier = string.Empty;
        private string TierProximityPercentage = string.Empty;
        private string StatusName = string.Empty;
        private string BucketIDsExceptTierPointAndPromo = string.Empty;
        private string BucketIDsExceptTierPointAndDcomp = string.Empty;
        private string BucketIDsExceptPromoAndDcomp = string.Empty;
        private string Outlet = string.Empty;
        private string TransactionType = string.Empty;
        private string PlayerLinkType = string.Empty;
        private string BucketIDsExceptTierPoint = string.Empty;
        private string AwardName = string.Empty;
        private string AwardStatusList = string.Empty;
        private string BucketIDsEarning = string.Empty;
        private string Transaction = string.Empty;
        private string RewardRuleStatus = string.Empty;
        private string BucketViewIDAwardSel = string.Empty;
        private string ReportType = string.Empty;
        private string CampaignCode = string.Empty;
        private string CampaignStatus = string.Empty;
        private string OfferName = string.Empty;
        private string DateFrom = string.Empty;
        private string DateTo = string.Empty;
        private string Operation = string.Empty;
        private string POSCheckNumber = string.Empty;
        private string BucketViewIDDcomp = string.Empty;
        private string PlanName = string.Empty;
        private string DCompNumber = string.Empty;
        private string BucketIDsExceptDcomp = string.Empty;
        private string ModificationType = string.Empty;
        private string ComporID = string.Empty;
        private string Private = string.Empty;
        private string ShowTaxFormDetail = string.Empty;
        private string CalYear = string.Empty;
        private string PropertyCorp = string.Empty;
        private string Reason = string.Empty;
        private string SSN = string.Empty;
        private string GroupName = string.Empty;
        private string Source = string.Empty;
        private string Options = string.Empty;
        private string OptionStatus = string.Empty;
        private string Action = string.Empty;
        /// <summary>
        /// The web application version
        /// </summary>
        private string WebAppVersion = string.Empty;        

        private const string FORMNAME = "FormName";
        private const string FORMXML  = "FormXML";
        private const string EMAILFORMNAME = "EmailTemplate";
        private const string USERTAG = "{User}";
        private const string REPORTDESCTAG = "{ReportName}";
        private const string REPORTUNIVERSALPLAYERID = "ReportUniversalPlayerId";
        private const string REPORTPLAYERID = "ReportPlayerId";
        private const string REPORTDESC = "ReportDesc";
        private const string SHOWTAXFORMDETAIL = "ShowTaxFormDetail";
        private const string CALYEAR = "CalYear";
        private const string PROPERTYCORP = "PropertyCorp";        
        private const string EMAILDOESNOTEXIST = "EmailNotExist";
        private const string CRNTYEAREMAILVALIDATIONMSG = "CrntYearEmailValidationMsg";
        private const string EMAILSUCCESS = "EmailSuccess";
        private const string EMAILSENDFAILED = "EmailError";
        private const string EMAILAUDIT = "Annual Activity Report E-mail Status";
        private const string REPORTGENERATIONAUDIT = "Annual Activity Report Generation Status";
        private const string EMAILAUDITTRANTYPE = "Report Generation - Annual Activity Report";
        private const string ANNUALACTIVITYREPORT = "/PlayerReports/AnnualActivityReport";        
        private const string ATTACHEDFILEPDFEXTENSION = ".pdf";
        private const string MODALPOPUP = "showModelPopupReport('{0}', '', '{1}','{2}');";        
        private const string PLAYERFULLNAME = "FullName";
        private const string ERRORMESSAGETYPE = "Error";        
        private const string SUCCESSMESSAGETYPE = "Success";
        private const string TRANTYPE = "INTERNALEMAIL";
        private const string EMAILBUTTONCSS = "btn btn-sm btn-info float-right";
        private const string CORPPROPREPORTPARAM = "CorpProp";
        private const string REPORTGENERATIONSUCCESS = "ReportGenerationSuccess";
        private const string REASON = "Reason";
        private const string GROUPNAME = "GroupName";
        private const string SOURCE = "Source";
        private const string OPTIONS = "Options";
        private const string OPTIONSTATUS = "OptionStatus";
        private const string ACTION = "Action";
        private const string ssnMaskedValue = "XXX-XX-{0}";

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            //rptViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            //rptViewer.ServerReport.ReportServerUrl = new Uri("http://reportserver/erports"); // Report Server URL
            //rptViewer.ServerReport.ReportPath = "EmployeeReport"; // Report Name
            //rptViewer.ShowParameterPrompts = false;
            //rptViewer.ShowPrintButton = true;

            //// Below code demonstrate the Parameter passing method. User only if you have parameters into the reports.
            //Microsoft.Reporting.WebForms.ReportParameter[] reportParameterCollection = new Microsoft.Reporting.WebForms.ReportParameter[1];
            //reportParameterCollection[0] = new Microsoft.Reporting.WebForms.ReportParameter();
            ////reportParameterCollection[0].Name = Perks.Constants.Pages.ClientAdmin.ShowInvoice.QueryStrings.INVOICEID;
            ////reportParameterCollection[0].Values.Add(Request.QueryString[Perks.Constants.Pages.ClientAdmin.ShowInvoice.QueryStrings.INVOICEID].ToString());
            ////MyReportViewer.ServerReport.SetParameters(reportParameterCollection);
            ScriptManager.GetCurrent(this).AsyncPostBackTimeout = 99999;
            if (Request.QueryString["ReportName"] != null)
            {
                ReportName = Convert.ToInt64(Request.QueryString["ReportName"]);
            }
            if (Request.QueryString["PropertyId"] != null)
            {
                PropertyId = Request.QueryString["PropertyId"].ToString().TrimEnd(',');
                PropertyId = string.Join(",", PropertyId.Split(',').OrderBy(s => s));
            }
            if (Request.QueryString["FromDate"] != null)
            {
                FromDate = Request.QueryString["FromDate"].ToString();
            }

            if (Request.QueryString["ToDate"] != null)
            {
                ToDate = Request.QueryString["ToDate"].ToString();
            }

            if (Request.QueryString["BucketViewIDs"] != null)
            {
                BucketViewIDs = Request.QueryString["BucketViewIDs"].ToString();
            }
            if (Request.QueryString["TransactionType"] != null)
            {
                TransactionType = Request.QueryString["TransactionType"];
            }
            if (Request.QueryString["BucketViewIDSel"] != null)
            {
                BucketViewIDSel = Request.QueryString["BucketViewIDSel"];
            }
            if (Request.QueryString["BucketIDsExceptPromo"] != null)
            {
                BucketIDsExceptPromo = Request.QueryString["BucketIDsExceptPromo"];
            }
            if (Request.QueryString["BucketIDs"] != null)
            {
                BucketIDs = Request.QueryString["BucketIDs"];
            }
            if (Request.QueryString["TransactionIDs"] != null)
            {
                TransactionIDs = Request.QueryString["TransactionIDs"];
            }
            if (Request.QueryString["EGMID"] != null)
            {
                EGMID = Request.QueryString["EGMID"];
            }
            if (Request.QueryString["UniversalPlayerId"] != null)
            {
                ViewState[REPORTUNIVERSALPLAYERID] =UniversalPlayerId = Request.QueryString["UniversalPlayerId"];
            }
            if (Request.QueryString["ForeignPropertyID"] != null)
            {
                ForeignPropertyID = Request.QueryString["ForeignPropertyID"];
            }
            if (Request.QueryString["PlayerId"] != null)
            {
                PlayerId = Request.QueryString["PlayerId"];
            }
            if (Request.QueryString["UniversalPlayerIds"] != null)
            {
                UniversalPlayerId = Request.QueryString["UniversalPlayerIds"];
            }
            if (Request.QueryString["UniversalPlayerID"] != null)
            {
                UniversalPlayerId = Request.QueryString["UniversalPlayerID"];
                //string externalPlayerID = string.Empty;
                //UniversalPlayerId = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(UniversalPlayerId.Trim(), out externalPlayerID);
            }
            if (Request.QueryString["BucketIDsExceptTierPointAndPromo"] != null)
            {
                BucketIDsExceptTierPointAndPromo = Request.QueryString["BucketIDsExceptTierPointAndPromo"];
            }
            if (Request.QueryString["BucketIDsExceptTierPointAndDcomp"] != null)
            {
                BucketIDsExceptTierPointAndDcomp = Request.QueryString["BucketIDsExceptTierPointAndDcomp"];
            }
            if (Request.QueryString["BucketIDsExceptPromoAndDcomp"] != null)
            {
                BucketIDsExceptPromoAndDcomp = Request.QueryString["BucketIDsExceptPromoAndDcomp"];
            }
            if (Request.QueryString["WebAppVersion"] != null)
            {
                WebAppVersion = Request.QueryString["WebAppVersion"];
            }
            if (Request.QueryString["Outlet"] != null)
            {
                Outlet = Request.QueryString["Outlet"];
            }
            if (Request.QueryString["Status"] != null)
            {
                Status = Request.QueryString["Status"];
            }
            if (Request.QueryString["StatusName"] != null)
            {
                StatusName = Request.QueryString["StatusName"];
            }
            if (Request.QueryString["StatusIDs"] != null)
            {
                StatusIDs = Request.QueryString["StatusIDs"];
            }
            if (Request.QueryString["TZ"] != null)
            {
                TZ = Request.QueryString["TZ"];
            }
            if (Request.QueryString["CUL"] != null)
            {
                CUL = Request.QueryString["CUL"];
            }
            if (Request.QueryString["AccountStatus"] != null)
            {
                AccountStatus = Request.QueryString["AccountStatus"];
            }
            if (Request.QueryString["MobileAccountStatus"] != null)
            {
                MobileAccountStatus = Request.QueryString["MobileAccountStatus"];
            }
            if (Request.QueryString["CreatedBy"] != null)
            {
                CreatedBy = Request.QueryString["CreatedBy"];
            }
            if (Request.QueryString["User"] != null)
            {
                UserName = Request.QueryString["User"].ToString();
            }
            if (Request.QueryString["PrizeName"] != null)
            {
                PrizeName = Request.QueryString["PrizeName"].ToString();
            }
            if (Request.QueryString["BucketIDExpiry"] != null)
            {
                BucketIDExpiry = Request.QueryString["BucketIDExpiry"].ToString();
            }

            if (Request.QueryString["ADGroupListIDs"] != null)
            {
                ADGroupListIDs = Request.QueryString["ADGroupListIDs"].ToString();
            }
            if (Request.QueryString["UploadFileName"] != null)
            {
                UploadFileName = Request.QueryString["UploadFileName"].ToString();
            }
            if (Request.QueryString["HostName"] != null)
            {
                HostName = Request.QueryString["HostName"].ToString();
            }
            if (Request.QueryString["LoginOutcome"] != null)
            {
                LoginOutcome = Request.QueryString["LoginOutcome"].ToString();
            }
            if (Request.QueryString["CurrentTier"] != null)
            {
                CurrentTier = Request.QueryString["CurrentTier"].ToString();
            }
            if (Request.QueryString["TierProximityPercentage"] != null)
            {
                TierProximityPercentage = Request.QueryString["TierProximityPercentage"].ToString();
            }
            if (Request.QueryString["PlayerLinkType"] != null)
            {
                PlayerLinkType = Request.QueryString["PlayerLinkType"].ToString();
            }
            if (Request.QueryString["AwardName"] != null)
            {
                AwardName = Request.QueryString["AwardName"];
            }
            if (Request.QueryString["AwardStatusList"] != null)
            {
                AwardStatusList = Request.QueryString["AwardStatusList"].ToString();
            }
            if (Request.QueryString["BucketIDsExceptTierPoint"] != null)
            {
                BucketIDsExceptTierPoint = Request.QueryString["BucketIDsExceptTierPoint"].ToString();
            }
            if (Request.QueryString["BucketIDsEarning"] != null)
            {
                BucketIDsEarning = Request.QueryString["BucketIDsEarning"].ToString();
            }
            if (Request.QueryString["RewardRuleStatus"] != null)
            {
                RewardRuleStatus = Request.QueryString["RewardRuleStatus"].ToString();
            }
            if (Request.QueryString["Transaction"] != null)
            {
                Transaction = Request.QueryString["Transaction"].ToString();
            }
            if (Request.QueryString["BucketViewIDAwardSel"] != null)
            {
                BucketViewIDAwardSel = Request.QueryString["BucketViewIDAwardSel"].ToString();
            }
            if (Request.QueryString["ReportType"] != null)
            {
                ReportType = Request.QueryString["ReportType"].ToString();
            }
            if (Request.QueryString["CampaignCode"] != null)
            {
                CampaignCode = Request.QueryString["CampaignCode"].ToString();
            }
            if (Request.QueryString["CampaignStatus"] != null)
            {
                CampaignStatus = Request.QueryString["CampaignStatus"].ToString();
            }
            if (Request.QueryString["OfferName"] != null)
            {
                OfferName = Request.QueryString["OfferName"].ToString();
            }
            if (Request.QueryString["DateFrom"] != null)
            {
                DateFrom = Request.QueryString["DateFrom"].ToString();
            }
            if (Request.QueryString["DateTo"] != null)
            {
                DateTo = Request.QueryString["DateTo"].ToString();
            }
            if (Request.QueryString["Operation"] != null)
            {
                Operation = Request.QueryString["Operation"];
            }
            if (Request.QueryString["PlanName"] != null)
            {
                PlanName = Request.QueryString["PlanName"];
            }
            if (Request.QueryString["BucketViewIDDcomp"] != null)
            {
                BucketViewIDDcomp = Request.QueryString["BucketViewIDDcomp"];
            }
            if (Request.QueryString["DCompNumber"] != null)
            {
                DCompNumber = Request.QueryString["DCompNumber"];
            }
            if (Request.QueryString["BucketIDsExceptDcomp"] != null)
            {
                BucketIDsExceptDcomp = Request.QueryString["BucketIDsExceptDcomp"];
            }
            if (Request.QueryString["ModificationType"] != null)
            {
                ModificationType = Request.QueryString["ModificationType"];
            }
            if (Request.QueryString["ComporID"] != null)
            {
                ComporID = Request.QueryString["ComporID"];
            }
            if (Request.QueryString["Private"] != null)
            {
                Private = Request.QueryString["Private"].ToString();
            }
            if (Request.QueryString[SHOWTAXFORMDETAIL] != null)
            {
                ShowTaxFormDetail = Request.QueryString[SHOWTAXFORMDETAIL].ToString();
            }
            if (Request.QueryString[CALYEAR] != null)
            {
                CalYear = Request.QueryString[CALYEAR].ToString();
            }
            if (Request.QueryString[PROPERTYCORP] != null)
            {
                PropertyCorp = Request.QueryString[PROPERTYCORP].ToString();
            }
            if (Request.QueryString[REASON] != null)
            {
                Reason = Request.QueryString[REASON].ToString();
            }
            if (Request.QueryString[GROUPNAME] != null)
            {
                GroupName = Request.QueryString[GROUPNAME].ToString();
            }
            if (Request.QueryString[SOURCE] != null)
            {
                Source = Request.QueryString[SOURCE].ToString();
            }
            if (Request.QueryString[OPTIONS] != null)
            {
                Options = Request.QueryString[OPTIONS].ToString();
            }
            if (Request.QueryString[ACTION] != null)
            {
                Action = Request.QueryString[ACTION].ToString();
            }
            if (Request.QueryString[OPTIONSTATUS] != null)
            {
                OptionStatus = Request.QueryString[OPTIONSTATUS].ToString();
            }
            if (!IsPostBack)
            {               
                GetReport();
                rptViewer.ServerReport.Refresh();
                DisableReportExportOption(new string[] { "PowerPoint", "TIFF file", "MHTML (web archive)", "XML file with report data", "Data Feed" });
            }
            else
            {
                AddEmailButton();             
            }
        }

        private void AddEmailButton()
        {
            Button emailButton = new Button();
            emailButton.Text = Globalize("EmailButtonText");
            emailButton.ID = "EmailButton";
            emailButton.ControlStyle.CssClass = EMAILBUTTONCSS;
            emailButton.Click += EmailButton_Click;
            Control toolBarControl = rptViewer.FindControl("toolbar");
            ((UpdatePanel)toolBarControl).ContentTemplateContainer.Controls.Add(emailButton);            
        }               

        private void DisableReportExportOption(string[] exportOptions)
        {
            foreach (var exportOption in exportOptions)
            {
                RenderingExtension extension = rptViewer.ServerReport.ListRenderingExtensions().ToList()
                    .Find(x => x.LocalizedName.Equals(exportOption, StringComparison.CurrentCultureIgnoreCase));
                if (extension != null)
                {
                    System.Reflection.FieldInfo fieldInfo = extension.GetType().GetField("m_isVisible", System.Reflection.BindingFlags.Instance
                        | System.Reflection.BindingFlags.NonPublic);
                    fieldInfo.SetValue(extension, false);
                }
            }
        }

        protected void EmailButton_Click(object sender, EventArgs e)
        {
            try
            {                
                var playerEmail = GetPlayerPreferredEmail();
                if (playerEmail is null || string.IsNullOrEmpty(playerEmail.EmailAddress))
                {
                    ShowPopUp(Globalize(ERRORMESSAGETYPE), Globalize(EMAILDOESNOTEXIST), MODALPOPUP, ERRORMESSAGETYPE, "EmailNotAvailable");
                    return;
                }

                byte[] reportBytes = rptViewer.ServerReport.Render("PDF");

                string byteString = Convert.ToBase64String(reportBytes);
                string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                string encryptedReportText = ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.Encrypt(byteString, encryptionKey);

                EmailMessage emailMessage = GetEmailMessage(encryptedReportText, playerEmail.EmailAddress);

                ATISerializer<EmailMessage> serializer = new ATISerializer<EmailMessage>();
                var emailMessageXml = serializer.Serialize(emailMessage);


                UC_ST_Transaction uC_ST_Transaction = new UC_ST_Transaction();
                uC_ST_Transaction.TransactionXML = emailMessageXml;
                uC_ST_Transaction.UniversalPlayerID = Convert.ToString(ViewState[REPORTUNIVERSALPLAYERID]);
                uC_ST_Transaction.TransactionType = TRANTYPE;
                uC_ST_Transaction.TransactionID = IdGenerator.Next();                
                uC_ST_Transaction.TransactionDateTime = DateTime.Now;

                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                RestApiHelper restApiAccessLayer = new RestApiHelper(connectionString, LoggingManagerSerilog.Log, Convert.ToInt64(Session["LoginUserId"]));
                restApiAccessLayer.PostPublisherMessage(uC_ST_Transaction, BusConstant.RoutingKey.OutboxEmail, uC_ST_Transaction.TransactionType);

                AuditActivity(EMAILAUDIT, EMAILAUDITTRANTYPE, $"{Globalize("ReportEmailAuditMessage")} {playerEmail.EmailAddress}");

                ShowPopUp(Globalize(SUCCESSMESSAGETYPE), Globalize(EMAILSUCCESS), MODALPOPUP, SUCCESSMESSAGETYPE, "EmailSuccessPopUp");                

            }
            catch(Exception ex)
            {
                LoggingManager.WriteError($"Error in sending e-mail. Exception{ex.ToString()}");
                ShowPopUp(Globalize(ERRORMESSAGETYPE), Globalize(EMAILSENDFAILED), MODALPOPUP, ERRORMESSAGETYPE, "EmailFailurePopUp");              
            }

        }
        private void AuditActivity(string fieldName, string transactiontype, string message)
        {
            if (ViewState[REPORTPLAYERID] != null)
            {
                DeliveryPlayerEnrollmentManager deliveryPlayerEnrollmentManager = new DeliveryPlayerEnrollmentManager();

                var objSessionInfo = (SessionInfo)Session["UserSessionData"];
                var userTransactionLogDetail = new List<UserTransactionLogDetail>()
                {
                    new UserTransactionLogDetail()
                    {
                        FieldName = fieldName,
                        From = string.Empty,
                        PlayerId = Convert.ToInt64(ViewState[REPORTPLAYERID]),
                        To =message
                    }
                };

                int weekNo = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

                long userTransactionTypeLogId = deliveryPlayerEnrollmentManager.GetUserTransactionLogTypeId(transactiontype);
                deliveryPlayerEnrollmentManager.AddUserPlayerTransactionLog(userTransactionTypeLogId, Convert.ToInt64(Session["DefaultProp"]), weekNo, userTransactionLogDetail, objSessionInfo.LoginName);
            }
            else
            {
                LoggingManager.WriteError($"PlayerId doesn't exist, skipping Audit");
            }
        }

        private void ShowPopUp(string popUpHeader, string message, string template, string popUpSelector, string scriptKey)
        {            
            string emailMessageText = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string emailMethod = string.Format(template, popUpHeader, popUpSelector, emailMessageText);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), scriptKey, emailMethod, true);
        }

        private PlayerEmail GetPlayerPreferredEmail()
        {
            if (ViewState[REPORTPLAYERID] != null)
            {
                return EnrollmentDAL.GetEmail(Convert.ToInt64(ViewState[REPORTPLAYERID]), null, isPreferredEmailRequired: true)?.FirstOrDefault();
            }
            else
            {
                return null;
            }
        }        

        private EmailMessage GetEmailMessage(string reportText, string playerEmailId)
        {
            var emailTemplate = GetEmailTemplate();
            var emailBody = CreateEmailBody(emailTemplate);

            EmailMessage emailMessage = new EmailMessage();
            emailMessage.AttachmentFileText = reportText;
            emailMessage.IsEncryptedAttachment = true;
            emailMessage.EmailSubject = Convert.ToString(ViewState[REPORTDESC]);
            emailMessage.EmailBody = emailBody;
            emailMessage.EmailTo = playerEmailId;
            emailMessage.FileNameForAttachment = emailMessage.EmailSubject+ ATTACHEDFILEPDFEXTENSION;

            return emailMessage;
        }        

        private string CreateEmailBody(string emailTemplate)
        {            
            return emailTemplate.Replace(USERTAG, Convert.ToString(ViewState[PLAYERFULLNAME])).Replace(REPORTDESCTAG, Convert.ToString(ViewState[REPORTDESC]));
        }

        private PlayerInfo GetPlayerDetail()
        {
            PlayerInfo playerInfo = PlayerDAL.getPlayerInfo(Convert.ToString(ViewState[REPORTUNIVERSALPLAYERID]))?.FirstOrDefault();            
            ViewState[PLAYERFULLNAME] = playerInfo?.FullName;
            return playerInfo;
        }

        private string GetPlayerSSN(PlayerInfo playerInfo)
        {
            var ssn = string.Empty;
            if (playerInfo == null)
            {
                return ssn;
            }
            ssn = PlayerDAL.GetPlayerSSN(Convert.ToString(ViewState[REPORTUNIVERSALPLAYERID]))?.Replace("-",string.Empty);
            if (string.IsNullOrEmpty(ssn))
            {
                return ssn;
            }
            ssn = string.Format(ssnMaskedValue, ssn.Substring(5));
            return ssn;
        }

        private string GetEmailTemplate()
        {
            DataSet dataSet= FormDAL.GetFormTemplate();
            if (dataSet != null && dataSet.Tables.Count > 0)
            {
                return dataSet.Tables[0].AsEnumerable().Where(s => s.Field<string>(FORMNAME).Equals(EMAILFORMNAME, StringComparison.InvariantCultureIgnoreCase)).
                                                        Select(x => x.Field<string>(FORMXML)).FirstOrDefault();
            }
            else
            {
                throw new ApplicationException("Email Template not found");
            }
        }

        /// <summary>
        /// Gets the report.
        /// </summary>
        private void GetReport()
        {
            bool isReportLoggingNeeded = false;
            String SUrl = string.Empty;
            string reportID = Request.QueryString["ReportName"].ToString();
            string rptName = string.Empty;

            DataSet dsreport = new DataSet();
            ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
            string reportURL = "";

            rptViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;          
            if (Convert.ToString(objConfigInfo.ReportServer).Contains("http"))
                SUrl = objConfigInfo.ReportServer;
            else
                SUrl = "http://" + objConfigInfo.ReportServer;

            rptViewer.ServerReport.ReportServerUrl = new Uri(SUrl);

            if (reportID != null)
            {
                dsreport = AdministrationReportDAL.GetReportDescription(Convert.ToInt64(reportID));
                if (dsreport.Tables.Count > 0)
                {
                    reportURL = dsreport.Tables[0].Rows[0]["ReportURL"].ToString();
                    ViewState[REPORTDESC]= dsreport.Tables[0].Rows[0]["ReportDesc"].ToString(); 
                    if (dsreport.Tables[0].Rows[0]["ReportName"].ToString() != "")
                        rptName = dsreport.Tables[0].Rows[0]["ReportName"].ToString();
                }

                if(rptName.Equals(ANNUALACTIVITYREPORT, StringComparison.InvariantCultureIgnoreCase))
                {
                    var playerInfo = GetPlayerDetail();
                    SSN = GetPlayerSSN(playerInfo);
                    if (playerInfo != null)
                    {                                                                    
                        ViewState[REPORTPLAYERID] = playerInfo.PlayerId;
                    }
                    isReportLoggingNeeded = true;
                    AddEmailButton();
                }

                ConfigInfo objConfig = ConfigDetailsDAL.Get("ReportServer");
                ConfigDetailValues objConfigValues = ConfigDetailsDAL.GetConfigDetailsById(objConfig.ReportServerId);
                rptViewer.ServerReport.ReportPath = rptName;

                IReportServerCredentials irsc = new CustomReportCredentials(objConfigValues.ConfigValue1, ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.Decrypt(objConfigValues.ConfigValue2, StaticGlobalInfo.objConfigInfo.EncryptionKey), objConfigValues.ConfigValue3);

                rptViewer.ServerReport.ReportServerCredentials = irsc;

                ReportParameterInfoCollection rptParameterInfo;
                try
                {
                    rptParameterInfo = rptViewer.ServerReport.GetParameters();
                }
                catch (Exception ex)
                {
                    rptViewer.Visible = false;
                    ErrorLoggerDAL.ErrorLog("GetReport", "Report Generation", ex.Message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "ReportError('Report server is not configured properly.','Report Server Error');", true);
                    return;
                }

                ReportParameter[] parameters = new ReportParameter[rptParameterInfo.Count];
                int i = 0;

                if (PropertyId != string.Empty && rptParameterInfo["PropertyID"] != null)
                {
                    parameters[i] = new ReportParameter("PropertyID", PropertyId, true);
                    i += 1;
                }
                if (EGMID != string.Empty && rptParameterInfo["EGMID"] != null)
                {
                    parameters[i] = new ReportParameter("EGMID", EGMID, true);
                    i += 1;
                }
                if (FromDate != string.Empty && rptParameterInfo["FromDate"] != null)
                {
                    parameters[i] = new ReportParameter("FromDate", FromDate, true);
                    i += 1;
                }
                if (ToDate != string.Empty && rptParameterInfo["ToDate"] != null)
                {
                    parameters[i] = new ReportParameter("ToDate", ToDate, true);
                    i += 1;
                }
                if (FromDate != string.Empty && rptParameterInfo["TransactionFrom"] != null)
                {
                    LoggingManager.WriteError("TransactionFrom:" + FromDate);
                    parameters[i] = new ReportParameter("TransactionFrom", FromDate, true);
                    i += 1;
                }
                if (ToDate != string.Empty && rptParameterInfo["TransactionTo"] != null)
                {
                    LoggingManager.WriteError("TransactionTo:" + ToDate);
                    parameters[i] = new ReportParameter("TransactionTo", ToDate, true);
                    i += 1;
                }


                if (UniversalPlayerId != string.Empty && rptParameterInfo["PlayerId"] != null)
                {
                    parameters[i] = new ReportParameter("PlayerId", UniversalPlayerId, true);
                    i += 1;
                }
                if (PlayerId != string.Empty && rptParameterInfo["PlayerId"] != null)
                {
                    parameters[i] = new ReportParameter("PlayerId", PlayerId, true);
                    i += 1;
                }
                if (Outlet != string.Empty && rptParameterInfo["Outlet"] != null)
                {
                    parameters[i] = new ReportParameter("Outlet", Outlet, true);
                    i += 1;
                }
                if (TransactionType != string.Empty && rptParameterInfo["TransactionType"] != null)
                {
                    parameters[i] = new ReportParameter("TransactionType", TransactionType, true);
                    i += 1;
                }
                if (UniversalPlayerId != string.Empty && rptParameterInfo["UniversalPlayerID"] != null)
                {
                    parameters[i] = new ReportParameter("UniversalPlayerID", UniversalPlayerId, true);
                    i += 1;
                }
                if (UniversalPlayerId != string.Empty && rptParameterInfo["UniversalPlayerIDs"] != null)
                {
                    parameters[i] = new ReportParameter("UniversalPlayerIDs", UniversalPlayerId, true);
                    i += 1;
                }

                if (!string.IsNullOrEmpty(BucketViewIDs) && rptParameterInfo["BucketViewIDs"] != null)
                {
                    parameters[i] = new ReportParameter("BucketViewIDs", BucketViewIDs, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketViewIDSel) && rptParameterInfo["BucketViewIDSel"] != null)
                {
                    parameters[i] = new ReportParameter("BucketViewIDSel", BucketViewIDSel, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptPromo) && rptParameterInfo["BucketIDsExceptPromo"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptPromo", BucketIDsExceptPromo, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDs) && rptParameterInfo["BucketIDs"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDs", BucketIDs, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(TransactionIDs) && rptParameterInfo["TransactionIDs"] != null)
                {
                    parameters[i] = new ReportParameter("TransactionIDs", TransactionIDs, true);
                    i += 1;
                }
                if (reportID != string.Empty && rptParameterInfo["ReportID"] != null)
                {
                    parameters[i] = new ReportParameter("ReportID", reportID, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(CreatedBy) && rptParameterInfo["CreatedBy"] != null)
                {
                    parameters[i] = new ReportParameter("CreatedBy", CreatedBy, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(UserName) && rptParameterInfo["User"] != null)
                {
                    parameters[i] = new ReportParameter("User", UserName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Status) && rptParameterInfo["Status"] != null)
                {
                    parameters[i] = new ReportParameter("Status", Status, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(StatusName) && rptParameterInfo["StatusName"] != null)
                {
                    parameters[i] = new ReportParameter("StatusName", StatusName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(StatusIDs) && rptParameterInfo["StatusIDs"] != null)
                {
                    parameters[i] = new ReportParameter("StatusIDs", StatusIDs, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(AccountStatus) && rptParameterInfo["AccountStatus"] != null)
                {
                    parameters[i] = new ReportParameter("AccountStatus", AccountStatus, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(MobileAccountStatus) && rptParameterInfo["MobileAccountStatus"] != null)
                {
                    parameters[i] = new ReportParameter("MobileAccountStatus", MobileAccountStatus, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(PrizeName) && rptParameterInfo["PrizeName"] != null)
                {
                    parameters[i] = new ReportParameter("PrizeName", PrizeName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(ADGroupListIDs) && rptParameterInfo["ADGroupListIDs"] != null)
                {
                    parameters[i] = new ReportParameter("ADGroupListIDs", ADGroupListIDs, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDExpiry) && rptParameterInfo["BucketIDExpiry"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDExpiry", BucketIDExpiry, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(UploadFileName) && rptParameterInfo["UploadFileName"] != null)
                {
                    parameters[i] = new ReportParameter("UploadFileName", UploadFileName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptTierPointAndPromo) && rptParameterInfo["BucketIDsExceptTierPointAndPromo"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptTierPointAndPromo", BucketIDsExceptTierPointAndPromo, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptTierPointAndDcomp) && rptParameterInfo["BucketIDsExceptTierPointAndDcomp"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptTierPointAndDcomp", BucketIDsExceptTierPointAndDcomp, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptPromoAndDcomp) && rptParameterInfo["BucketIDsExceptPromoAndDcomp"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptPromoAndDcomp", BucketIDsExceptPromoAndDcomp, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(HostName) && rptParameterInfo["HostName"] != null)
                {
                    parameters[i] = new ReportParameter("HostName", HostName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(CUL) && rptParameterInfo["CUL"] != null)
                {
                    parameters[i] = new ReportParameter("CUL", CUL, true);
                    i += 1;
                }

                if (!string.IsNullOrEmpty(TZ) && rptParameterInfo["TZ"] != null)
                {
                    parameters[i] = new ReportParameter("TZ", TZ, true);
                    i += 1;
                }


                if (!string.IsNullOrEmpty(LoginOutcome) && rptParameterInfo["LoginOutcome"] != null)
                {
                    parameters[i] = new ReportParameter("LoginOutcome", LoginOutcome, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(ForeignPropertyID) && rptParameterInfo["ForeignPropertyID"] != null)
                {
                    parameters[i] = new ReportParameter("ForeignPropertyID", ForeignPropertyID, true);
                    i += 1;
                }

                if (!string.IsNullOrEmpty(CurrentTier) && rptParameterInfo["CurrentTier"] != null)
                {
                    parameters[i] = new ReportParameter("CurrentTier", CurrentTier, true);
                    i += 1;
                }

                if (WebAppVersion != string.Empty && rptParameterInfo["WebAppVersion"] != null)
                {
                    parameters[i] = new ReportParameter("WebAppVersion", WebAppVersion, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(TierProximityPercentage) && rptParameterInfo["TierProximityPercentage"] != null)
                {
                    parameters[i] = new ReportParameter("TierProximityPercentage", TierProximityPercentage, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(PlayerLinkType) && rptParameterInfo["PlayerLinkType"] != null)
                {
                    parameters[i] = new ReportParameter("PlayerLinkType", PlayerLinkType, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptTierPoint) && rptParameterInfo["BucketIDsExceptTierPoint"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptTierPoint", BucketIDsExceptTierPoint, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(AwardName) && rptParameterInfo["AwardName"] != null)
                {
                    parameters[i] = new ReportParameter("AwardName", AwardName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsEarning) && rptParameterInfo["BucketIDsEarning"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsEarning", BucketIDsEarning, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(AwardStatusList) && rptParameterInfo["AwardStatusList"] != null)
                {
                    parameters[i] = new ReportParameter("AwardStatusList", AwardStatusList, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(RewardRuleStatus) && rptParameterInfo["RewardRuleStatus"] != null)
                {
                    parameters[i] = new ReportParameter("RewardRuleStatus", RewardRuleStatus, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Transaction) && rptParameterInfo["Transaction"] != null)
                {
                    parameters[i] = new ReportParameter("Transaction", Transaction, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketViewIDAwardSel) && rptParameterInfo["BucketViewIDAwardSel"] != null)
                {
                    parameters[i] = new ReportParameter("BucketViewIDAwardSel", BucketViewIDAwardSel, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(ReportType) && rptParameterInfo["ReportType"] != null)
                {
                    parameters[i] = new ReportParameter("ReportType", ReportType, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(CampaignCode) && rptParameterInfo["CampaignCode"] != null)
                {
                    parameters[i] = new ReportParameter("CampaignCode", CampaignCode, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(CampaignStatus) && rptParameterInfo["CampaignStatus"] != null)
                {
                    parameters[i] = new ReportParameter("CampaignStatus", CampaignStatus, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(OfferName) && rptParameterInfo["OfferName"] != null)
                {
                    parameters[i] = new ReportParameter("OfferName", OfferName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(DateFrom) && rptParameterInfo["DateFrom"] != null)
                {
                    parameters[i] = new ReportParameter("DateFrom", DateFrom, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(DateTo) && rptParameterInfo["DateTo"] != null)
                {
                    parameters[i] = new ReportParameter("DateTo", DateTo, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Operation) && rptParameterInfo["Operation"] != null)
                {
                    parameters[i] = new ReportParameter("Operation", Operation, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(PlanName) && rptParameterInfo["PlanName"] != null)
                {
                    parameters[i] = new ReportParameter("PlanName", PlanName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketViewIDDcomp) && rptParameterInfo["BucketViewIDDcomp"] != null)
                {
                    parameters[i] = new ReportParameter("BucketViewIDDcomp", BucketViewIDDcomp, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(DCompNumber) && rptParameterInfo["DCompNumber"] != null)
                {
                    parameters[i] = new ReportParameter("DCompNumber", DCompNumber, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(BucketIDsExceptDcomp) && rptParameterInfo["BucketIDsExceptDcomp"] != null)
                {
                    parameters[i] = new ReportParameter("BucketIDsExceptDcomp", BucketIDsExceptDcomp, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(ModificationType) && rptParameterInfo["ModificationType"] != null)
                {
                    parameters[i] = new ReportParameter("ModificationType", ModificationType, true);
                    i += 1;
                }
                if (ComporID != string.Empty && rptParameterInfo["ComporID"] != null)
                {
                    parameters[i] = new ReportParameter("ComporID", ComporID, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Private) && rptParameterInfo["IsPrivate"] != null)
                {
                    parameters[i] = new ReportParameter("IsPrivate", Private, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(ShowTaxFormDetail) && rptParameterInfo[SHOWTAXFORMDETAIL] != null)
                {
                    parameters[i] = new ReportParameter(SHOWTAXFORMDETAIL, ShowTaxFormDetail, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(CalYear) && rptParameterInfo[CALYEAR] != null)
                {
                    parameters[i] = new ReportParameter(CALYEAR, CalYear, true);
                    i += 1;
                }               
                if (!string.IsNullOrEmpty(PropertyCorp) && rptParameterInfo[CORPPROPREPORTPARAM] != null)
                {
                    parameters[i] = new ReportParameter(CORPPROPREPORTPARAM, PropertyCorp, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Reason) && rptParameterInfo[REASON] != null)
                {
                    parameters[i] = new ReportParameter(REASON, Reason, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(SSN) && rptParameterInfo["SSN"] != null)
                {
                    parameters[i] = new ReportParameter("SSN", SSN, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(GroupName) && rptParameterInfo[GROUPNAME] != null)
                {
                    parameters[i] = new ReportParameter(GROUPNAME, GroupName, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Source) && rptParameterInfo[SOURCE] != null)
                {
                    parameters[i] = new ReportParameter(SOURCE, Source, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Options) && rptParameterInfo[OPTIONS] != null)
                {
                    parameters[i] = new ReportParameter(OPTIONS, Options, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(Action) && rptParameterInfo[ACTION] != null)
                {
                    parameters[i] = new ReportParameter(ACTION, Action, true);
                    i += 1;
                }
                if (!string.IsNullOrEmpty(OptionStatus) && rptParameterInfo[OPTIONSTATUS] != null)
                {
                    parameters[i] = new ReportParameter(OPTIONSTATUS, OptionStatus, true);
                    i += 1;
                }
                try
                {
                    foreach (ReportParameter parameter in parameters)
                    {
                        if (parameter != null)
                        {
                            LoggingManager.WriteInfo("ParametersToReportViewer:" + parameter.Name + "=" + parameter.Values[0]);
                        }
                    }

                    rptViewer.ServerReport.SetParameters(parameters.Where(x => x != null));
                    rptViewer.ShowParameterPrompts = (reportURL.ToUpper() == "SHOWPARAMETER");                    
                    rptViewer.ServerReport.Refresh();
                    rptViewer.ZoomMode = ZoomMode.PageWidth;
                    rptViewer.ServerReport.Timeout = 999999;                    
                  
                    if(isReportLoggingNeeded)
                    {
                        AuditActivity(REPORTGENERATIONAUDIT, EMAILAUDITTRANTYPE, Globalize(REPORTGENERATIONSUCCESS));
                    }
                }
                catch (Exception Ex)
                {
                    ErrorLoggerDAL.ErrorLog("GetReport", "Report Generation", Ex.ToString());
                }
            }
        }
    }

    /// <summary>
    /// Class CustomReportCredentials.
    /// </summary>
    /// <seealso cref="Microsoft.Reporting.WebForms.IReportServerCredentials" />
    public class CustomReportCredentials : IReportServerCredentials
    {
        /// <summary>
        /// The user name
        /// </summary>
        private string _UserName;

        /// <summary>
        /// The pass word
        /// </summary>
        private string _PassWord;

        /// <summary>
        /// The domain name
        /// </summary>
        private string _DomainName;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomReportCredentials"/> class.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="PassWord">The pass word.</param>
        /// <param name="DomainName">Name of the domain.</param>
        public CustomReportCredentials(string UserName, string PassWord, string DomainName)
        {
            _UserName = UserName;
            _PassWord = PassWord;
            _DomainName = DomainName;
        }

        /// <summary>
        /// Gets or sets the <see cref="T:System.Security.Principal.WindowsIdentity" /> of the user to impersonate when the <see cref="T:Microsoft.Reporting.WebForms.ReportViewer" /> control connects to a report server.
        /// </summary>
        /// <value>The impersonation user.</value>
        public System.Security.Principal.WindowsIdentity ImpersonationUser
        {
            get { return null; }
        }

        /// <summary>
        /// Gets or sets the network credentials that are used for authentication with the report server.
        /// </summary>
        /// <value>The network credentials.</value>
        public ICredentials NetworkCredentials
        {
            get { return new NetworkCredential(_UserName, _PassWord, _DomainName); }
        }

        /// <summary>
        /// Gets the forms credentials.
        /// </summary>
        /// <param name="authCookie">The authentication cookie.</param>
        /// <param name="user">The user.</param>
        /// <param name="password">The password.</param>
        /// <param name="authority">The authority.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool GetFormsCredentials(out Cookie authCookie, out string user,
         out string password, out string authority)
        {
            authCookie = null;
            user = password = authority = null;
            return false;
        }
    }
}