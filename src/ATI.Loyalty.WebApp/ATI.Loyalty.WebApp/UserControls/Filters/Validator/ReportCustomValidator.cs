using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.ReportFilterHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls.Filters.Validator
{
    /// <summary>
    /// It validates the report controls data according to dbo.UC_X_ReportParameterAttributes "Validator" attribute.
    /// e.g In case of Validator attribute set as-{"ConnectionKey":"ReportingDB.ConnectionString", "CommandName":"USP_UC_RPT_UniversalAnnualActivityValidation_sel","Param":[{"Key":"CalYear", "Value": "@CalYear"},
    /// {"Key":"PropertyCorp", "Value": "@CorpProp"}],"Type":"NonQrySQL", "OutResultName":"@IsError"}
    /// Here "CalYear" and "PropertyCorp" ReportParameters values are passed to USP_UC_RPT_UniversalAnnualActivityValidation_sel SP in ReportingDB and validation result is expected in "OutResultName".
    /// </summary>
    public class ReportCustomValidator : BaseValidator, IReportUserControl
    {
        public ReportCustomValidator()
        {
            ControlsListToValidate = new Dictionary<string, IReportUserControl>();
        }   
        public string CustomErrorMessage { get; set; }        
        public Dictionary<string, IReportUserControl> ControlsListToValidate { get; set; }
        public ReportCommandJsonModel CommandJsonModel{ get; set; }
        public long DefaultPropertyId { get; set; }
        public bool ValidationResult  { get; set; }

        protected override bool EvaluateIsValid()
        {
            IDictionary<string, object> parametersForSP = new Dictionary<string, object>();            
           
            if (Page.IsPostBack)
            {
                foreach (var item in ControlsListToValidate)
                {
                    string parameterValueQueryString = item.Value.GetQueryString();
                    if (!string.IsNullOrEmpty(parameterValueQueryString))
                    {
                        string[] paramValueString = parameterValueQueryString.Split('=');
                        parametersForSP.Add(item.Key, paramValueString[1]);
                    }
                }                
            }
            CommandJsonModel.Param = parametersForSP;
            var validationResultObject=ReportFilterCommandFactory.GetInstance(CommandJsonModel).Execute(WebAppPageHelper.GetPropertyDateTime(DefaultPropertyId));
            Boolean.TryParse(validationResultObject?.ToString(), out bool validationResult);            
            ValidationResult = validationResult;
            return !validationResult;
            
        }       

        public ReportFilter FilterInfo { get; set; }
        
        protected override bool ControlPropertiesValid()
        {            
            return true;
        }

        public void Bind(object dataSource, string dataTextField, string dataValueField)
        {
            return;
        }

        public string GetQueryString()
        {
            return string.Empty;
        }
    }
}