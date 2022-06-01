using ATI.Loyalty.Common.Shared.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.UserControls.Filters
{
    public interface IReportUserControl
    {
        ReportFilter FilterInfo { get; set; }
        void Bind(object dataSource, string dataTextField, string dataValueField);
        string GetQueryString();
    }
}   