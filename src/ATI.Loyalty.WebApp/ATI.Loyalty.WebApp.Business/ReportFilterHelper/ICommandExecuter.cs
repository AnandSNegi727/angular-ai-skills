using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ReportFilterHelper
{
    public interface ICommandExecuter
    {
        object Execute(ReportCommandJsonModel reportCommandJsonModel, DateTime currentPropertyDateTime);
    }

}
