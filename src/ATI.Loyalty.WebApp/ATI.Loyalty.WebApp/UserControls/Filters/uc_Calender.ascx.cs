using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using DAL = BUSINESS.DAL;
using System.Linq;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using BUSINESS.ReportFilterHelper;
using ATI.Loyalty.WebApp.Business;
using System.Reflection;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public partial class uc_Calender : UserControl, IReportUserControl
    {
        private const string UcData = "UcData";
        public string displayEndTime = "11:59:59 PM";
        public string displayStartTime = "12:00:00 AM";
        private const string dateFormat = "M/d/yyyy hh:mm tt K";
        private const string dateFormatGaming = "M/d/yyyy K";
        private const string dateFormatWithoutTime = "M/d/yyyy";
        ITimeZoneWrapper _timeZoneWrapper = new TimeZoneWrapper();

        public string defaultFromDate { get; set; }
        public string defaultToDate { get; set; }
        public ReportFilter FilterInfo { get; set; }

        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {

        }

        public string GetQueryString()
        {
            ManageTextBox();

            string getDate = GetDate();
            return getDate;
        }

        public DateTime PropertyGamingDateTime { get => _timeZoneWrapper.GetPropertyGamingDate(Convert.ToInt64(Session["DefaultProp"]), DateTimeOffset.Now); }

        public DateTime PropertyTransactionDateTime { get => _timeZoneWrapper.GetPropertyTimeZoneDate(_timeZoneWrapper.GetTimeZoneInfo(Convert.ToInt64(Session["DefaultProp"])),DateTimeOffset.Now).DateTime; }
        public bool IsGamingDate { get; set; }

        private string ReturnDate(string frmDate, string todate)
        {
            string returnDate = "";
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DateFrom) && FilterInfo.Attributes.ContainsKey(ReportAttribute.DateTo))
            {
                returnDate = $"&{(string)GetLocalResourceObject("lblDateFrom")}{Server.UrlEncode(frmDate)}&{(string)GetLocalResourceObject("lblDateTo")}{Server.UrlEncode(todate)}";
            }
            else
            {
                returnDate = $"&{(string)GetLocalResourceObject("lblFromDate")}{Server.UrlEncode(frmDate)}&{(string)GetLocalResourceObject("lblToDate")}{Server.UrlEncode(todate)}";
            }
            return returnDate;
        }

        private string GetDate()
        {
            string date = string.Empty;
            string frmDate = null;
            string returndate = string.Empty;
            string todate = string.Empty;
            string fromTime = string.Empty;
            string endTime = string.Empty;
            string fromDatetime = string.Empty;
            string toDate = string.Empty;
            TimeSpan timeSpan = TimeSpan.Parse(Session["OffsetByProperty"].ToString());
            DateTimeOffset dateTimeOffsetToDate;
            DateTimeOffset dateTimeOffsetFrmDate;
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming) && Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsGaming]))
            {
                lbltotime.Visible = false;
                lblfromtime.Visible = false;
                string ToDate = txtEndDate.Text;
                string FromDate = txtStartDate.Text;
                DateTime dateTimeTo = DateTime.ParseExact(ToDate, dateFormatWithoutTime, null);
                DateTime dateTimeFrm = DateTime.ParseExact(FromDate, dateFormatWithoutTime, null);
                dateTimeOffsetToDate = new DateTimeOffset(dateTimeTo, timeSpan);
                dateTimeOffsetFrmDate = new DateTimeOffset(Convert.ToDateTime(dateTimeFrm), timeSpan);
                frmDate = dateTimeOffsetFrmDate.ToString(dateFormatGaming);
                todate = dateTimeOffsetToDate.ToString(dateFormatGaming);
            }
            else
            {
                string DateFrom = $"{txtStartDate.Text} {txtStartTime.Text}";
                string dateTo = $"{txtEndDate.Text} {txtEndTime.Text}";
                DateTime dateTimefrm = DateTime.ParseExact(DateFrom, "M/d/yyyy h:mm tt", null);
                DateTime dateTimeTo = DateTime.ParseExact(dateTo, "M/d/yyyy h:mm tt", null);
                dateTimeOffsetFrmDate = new DateTimeOffset(dateTimefrm, timeSpan);
                dateTimeOffsetToDate = new DateTimeOffset(dateTimeTo, timeSpan);
                frmDate = dateTimeOffsetFrmDate.ToString(dateFormat);
                todate = dateTimeOffsetToDate.ToString(dateFormat);

            }
            date = ReturnDate(frmDate, todate);
            if (date != "")
            {
                returndate = date;
            }
            defaultFromDate = dateTimeOffsetFrmDate.ToString(dateFormatWithoutTime);
            defaultToDate = dateTimeOffsetToDate.ToString(dateFormatWithoutTime);
            return returndate;
        }

        private bool IsValidDateTime(string txtDate)
        {
            DateTime tmp;
            if (!DateTime.TryParse(txtDate, out tmp))
            {
                return true;
            }
            else if (tmp < new DateTime(1900, 1, 1) || tmp > new DateTime(2900, 1, 1))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            txtStartDate.Attributes.Add("data-target", "#startDate" + FilterInfo.ParameterName);
            txtStartTime.Attributes.Add("data-target", "#startTime" + FilterInfo.ParameterName);
            txtEndDate.Attributes.Add("data-target", "#endDate" + FilterInfo.ParameterName);
            txtEndTime.Attributes.Add("data-target", "#endTime" + FilterInfo.ParameterName);            
            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsVisible))
            {
                if (Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsVisible]))
                {
                    divEndDate.Visible = false;
                    divStartDate.Visible = false;
                    divStartTime.Visible = false;
                    divEndTime.Visible = false;
                    lbltotime.Visible = false;
                    lblfromtime.Visible = false;
                }
            }
            else
            {
                if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming) && Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsGaming]))
                {
                    IsGamingDate = true;
                    divStartTime.Visible = false;
                    divEndTime.Visible = false;
                    lbltotime.Visible = false;
                    lblfromtime.Visible = false;
                    lbltodate.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.TransactionTo]);
                    lblfromdate.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.TransactionFrom]);
                    if (string.IsNullOrEmpty(txtStartDate.Text))
                    {
                        //For any report where we want to configure a starting gaming date, please add the ReportParameterAttributes "DefaultValue" for the "Calendar" Parameter.”     
                        int previousDays = (FilterInfo.Attributes.ContainsKey(ReportAttribute.DefaultValue)
                                            && Convert.ToInt32(FilterInfo.Attributes[ReportAttribute.DefaultValue]) > 0) ? Convert.ToInt32(FilterInfo.Attributes[ReportAttribute.DefaultValue]) : 2;
                        defaultFromDate = txtStartDate.Text = PropertyGamingDateTime.AddDays(-previousDays).ToString(dateFormatWithoutTime);
                    }
                    if (string.IsNullOrEmpty(txtEndDate.Text))
                    {
                        if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsGaming) && Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsGaming]))
                        {
                            defaultToDate = txtEndDate.Text = PropertyGamingDateTime.AddDays(-1).ToString(dateFormatWithoutTime);
                        }
                        else
                        {
                            defaultToDate = txtEndDate.Text = PropertyGamingDateTime.AddDays(-1).ToString(dateFormatWithoutTime);
                        }                  
                    }
                }
                else
                {
                    IsGamingDate = false;
                    divStartTime.Visible = true;
                    divEndTime.Visible = true;
                    lbltotime.Visible = true;
                    lblfromtime.Visible = true;
                    //TransactionFrom:  We are expecting the JSON value in TransactionFrom, such as {"Key":"CreatedFromDate","Value":"1900-01-01"}, to set the default value
                    //in the FromDate textbox. The processing of this JSON is implemented only when IsGaming is set to false.
                    if (FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionFrom) && !string.IsNullOrEmpty(FilterInfo.Attributes[ReportAttribute.TransactionFrom]))
                    {
                        string attValue = FilterInfo.Attributes[ReportAttribute.TransactionFrom];
                        if (IsValidJson(attValue))
                        {
                            UserControlJSON objTransactionFrom = ReportFilterCommandFactory.JsonDeserialize<UserControlJSON>(attValue);
                            lblfromdate.Text = (string)GetLocalResourceObject(objTransactionFrom?.Key);
                            defaultFromDate = txtStartDate.Text = Convert.ToDateTime(objTransactionFrom?.Value).ToString(dateFormatWithoutTime);
                            txtStartTime.Text = displayStartTime;
                        }
                        else
                        {
                            lblfromdate.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.TransactionFrom]);
                        }
                    }
                    else
                    {
                        lblfromdate.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DateFrom]);
                    }
                    lblfromtime.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[(FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionFromTime) && !string.IsNullOrEmpty(FilterInfo.Attributes[ReportAttribute.TransactionFromTime])) ? ReportAttribute.TransactionFromTime : ReportAttribute.DateFromTime]);
                    lbltodate.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[(FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionTo) && !string.IsNullOrEmpty(FilterInfo.Attributes[ReportAttribute.TransactionTo])) ? ReportAttribute.TransactionTo : ReportAttribute.DateTo]);
                    lbltotime.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[(FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionToTime) && !string.IsNullOrEmpty(FilterInfo.Attributes[ReportAttribute.TransactionToTime])) ? ReportAttribute.TransactionToTime : ReportAttribute.DateToTime]);

                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                    if (string.IsNullOrEmpty(txtStartDate.Text) && string.IsNullOrEmpty(txtStartTime.Text))
                    {
                        defaultFromDate = txtStartDate.Text = PropertyTransactionDateTime.AddDays(-1).ToString(dateFormatWithoutTime);
                        txtStartTime.Text = displayStartTime;
                    }
                    if (string.IsNullOrEmpty(txtEndDate.Text) && string.IsNullOrEmpty(txtEndTime.Text))
                    {
                        defaultToDate = txtEndDate.Text = PropertyTransactionDateTime.AddDays(-1).ToString(dateFormatWithoutTime);
                        txtEndTime.Text = displayEndTime;
                    }
                }
            }
        }

        private bool IsValidJson(string strInput)
        {
            if (string.IsNullOrWhiteSpace(strInput)) { return false; }
            strInput = strInput.Trim();
            if ((strInput.StartsWith("{") && strInput.EndsWith("}")) || //For object
                (strInput.StartsWith("[") && strInput.EndsWith("]"))) //For array
            {
                try
                {
                    var obj = JToken.Parse(strInput);
                    return true;
                }
                catch (JsonReaderException jex)
                {
                    //Exception in parsing json
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, jex.ToString());
                    return false;
                }
                catch (Exception ex) //some other exception
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private void ManageTextBox()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(Session[UcData])))
            {
                var objUserControlJson = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserControlJSON>>(Convert.ToString(Session[UcData])).Distinct().ToList();
                if (objUserControlJson.Count > 0)
                {
                    txtStartDate.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Key.Equals("#" + (FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionFrom) == true ? FilterInfo.Attributes[ReportAttribute.TransactionFrom] : FilterInfo.Attributes[ReportAttribute.DateFrom]))).Distinct().FirstOrDefault().Value;
                    txtStartTime.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Key.Equals("#" + (FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionFromTime) == true ? FilterInfo.Attributes[ReportAttribute.TransactionFromTime] : FilterInfo.Attributes[ReportAttribute.DateFromTime]))).Distinct().FirstOrDefault().Value;
                    txtEndDate.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Key.Equals("#" + (FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionTo) == true ? FilterInfo.Attributes[ReportAttribute.TransactionTo] : FilterInfo.Attributes[ReportAttribute.DateTo]))).Distinct().FirstOrDefault().Value;
                    txtEndTime.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Key.Equals("#" + (FilterInfo.Attributes.ContainsKey(ReportAttribute.TransactionToTime) == true ? FilterInfo.Attributes[ReportAttribute.TransactionToTime] : FilterInfo.Attributes[ReportAttribute.DateToTime]))).Distinct().FirstOrDefault().Value;
                }
            }
        }
    }
}