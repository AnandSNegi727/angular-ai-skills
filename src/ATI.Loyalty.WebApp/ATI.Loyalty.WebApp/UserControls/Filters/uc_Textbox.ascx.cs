using BUSINESS.ReportFilterHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public partial class uc_Textbox : System.Web.UI.UserControl, IReportUserControl
    {
        private const string UcData = "UcData";
        private const string Numeric = "Numeric";
        private const string Prize = "Prize";
        private const string PrizeName = "PrizeName";
        private const string File = "File";
        private const string Range = "Range";
        private const string Regex = "Regex";

        #region[Properties]

        public string ValidationExpression { get; set; }
        public ReportFilter FilterInfo { get; set; }

        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {

        }
        private void ManageTextBox()
        {            
            string attValue = string.Empty;
            RangeValidator rangeValidator = new RangeValidator();
            if (!string.IsNullOrEmpty(Convert.ToString(Session[UcData])))
            {
                if (FilterInfo.Attributes.ContainsKey(ReportAttribute.Validator))
                {
                    attValue = FilterInfo.Attributes[ReportAttribute.Validator];
                }
                if (IsValidJson(attValue) == true)
                {
                    List<string> obj = ReportFilterCommandFactory.JsonDeserialize<List<string>>(attValue);
                    rangeValidator = ReportFilterCommandFactory.JsonDeserialize<RangeValidator>(attValue);
                }
                var objUserControlJson = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserControlJSON>>(Convert.ToString(Session[UcData])).Distinct().ToList();
                if (objUserControlJson.Count > 0)
                {

                    if (rangeValidator.Type == Range)
                    {
                        txtRange.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Value != null).Distinct().FirstOrDefault().Value;
                    }
                    else if (attValue == Numeric)
                    {
                        txtNumeric.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Value != null).Distinct().FirstOrDefault().Value;
                    }
                    else if (attValue.IsIn(Prize, PrizeName, File))
                    {
                        txtPrize.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Value != null).Distinct().FirstOrDefault().Value;
                    }
                    //else if (rangeValidator.Type == Regex)
                    //{
                    //    txtMax.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Value != null).Distinct().FirstOrDefault().Value;
                    //}
                    else
                    {
                        txtIds.Text = objUserControlJson.Where(a => a.Type.Equals(FilterInfo.ParameterName) && a.Value != null).Distinct().FirstOrDefault().Value;
                    }
                }
            }
        }


        public string GetQueryString()
        {
            ManageTextBox();
            string temp = "";
            string txtValue = "";
            if (txtIds.Text != "")
            {
                string displayname = FilterInfo.ParameterName;
                txtValue = txtIds.Text.Trim();
                txtValue.Split(',').Distinct().ToList().ForEach(k => temp += k + ",");
                txtValue = temp.Trim(',');
                return $"&{displayname}={txtValue}";
            }
            if (txtPrize.Text != "")
            {
                string displayname = FilterInfo.ParameterName;
                txtValue = txtPrize.Text.Trim();
                txtValue.Split(',').Distinct().Select(s => s.Trim()).ToList().ForEach(k => temp += k + ",");
                txtValue = temp.Trim(',');
                return $"&{displayname}={Server.UrlEncode(txtValue)}";
            }
            if (txtRange.Text != "")
            {
                string displayname = FilterInfo.ParameterName;
                txtValue = txtRange.Text.Trim();
                return $"&{displayname}={txtValue}";
            }
            if (txtNumeric.Text != "")
            {
                string displayname = FilterInfo.ParameterName;
                txtValue = txtNumeric.Text.Trim();
                return $"&{displayname}={txtValue}";
            }
            else
            {
                return "";
            }
        }

        private static bool IsValidJson(string strInput)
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
                    Console.WriteLine(jex.Message);
                    return false;
                }
                catch (Exception ex) //some other exception
                {
                    Console.WriteLine(ex.ToString());
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            IsMandatory();
            RangeValidator rangeValidator = new RangeValidator();

            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.Validator))
            {
                string attValue = FilterInfo.Attributes[ReportAttribute.Validator];
                if (IsValidJson(attValue) == true)
                {
                    List<string> obj = ReportFilterCommandFactory.JsonDeserialize<List<string>>(attValue);
                    rangeValidator = ReportFilterCommandFactory.JsonDeserialize<RangeValidator>(attValue);
                }

                if (rangeValidator.Max != null && rangeValidator.Type == Range && rangeValidator.Type != Regex)
                {
                    txtIds.Visible = false;
                    txtPrize.Visible = false;
                    txtRange.Visible = true;
                    if (txtRange.Text == "")
                    {
                        txtRange.Text = FilterInfo.Attributes[ReportAttribute.DefaultValue];
                    }
                }
                if (rangeValidator.Type == Regex)
                {
                    RegularExpressionValidator1.ValidationExpression = "^(?:[^,]{" + rangeValidator.Min + "," + rangeValidator.Max + "},)*[^,]{" + rangeValidator.Min + "," + rangeValidator.Max + "}$";
                    ValidationExpression = string.Empty;
                    ValidationExpression = "^(?:[^,]{" + rangeValidator.Min + "," + rangeValidator.Max + "},)*[^,]{" + rangeValidator.Min + "," + rangeValidator.Max + "}$";
                    txtIds.Visible = true;
                }

                if (attValue == Numeric)
                {
                    txtIds.Visible = false;
                    txtPrize.Visible = false;
                    txtRange.Visible = false;
                    txtNumeric.Visible = true;
                }
                else if (attValue == Prize || attValue == PrizeName)
                {
                    txtPrize.Visible = true;
                    txtIds.Visible = false;
                    txtNumeric.Visible = false;
                    txtRange.Visible = false;
                }
                else if (attValue == File)
                {
                    txtPrize.Visible = true;
                    txtIds.Visible = false;
                    txtNumeric.Visible = false;
                    txtRange.Visible = false;
                }
               
                if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DisplayName))
                {
                    lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DisplayName]);
                }
                else
                {
                    lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.ParameterName);
                }

            }
            else
            {
                txtIds.Visible = true;
                if (FilterInfo.Attributes.ContainsKey(ReportAttribute.DisplayName))
                {
                    lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.DisplayName]);
                }
                else
                {
                    lblParamName.Text = (string)GetLocalResourceObject(FilterInfo.ParameterName);
                }
            }
			if (FilterInfo.Attributes.ContainsKey(ReportAttribute.ToolTip))
			{
				txtPrize.ToolTip = (string)GetLocalResourceObject(FilterInfo.Attributes[ReportAttribute.ToolTip]);
			}
        }
        private void IsMandatory()
        {            

            if (FilterInfo.Attributes.ContainsKey(ReportAttribute.IsMandatory))
            {
                ReqtxtIds.Enabled = Convert.ToBoolean(FilterInfo.Attributes[ReportAttribute.IsMandatory]);                
            }            

        }
    }
}