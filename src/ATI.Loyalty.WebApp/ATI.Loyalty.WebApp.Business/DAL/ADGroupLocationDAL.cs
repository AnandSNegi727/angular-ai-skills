using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;

namespace BUSINESS.DAL
{
    public class ADGroupLocationDAL
    {
        public DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet DSProperty = new DataSet();
            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_GETUSERPROPACCESS");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);

            try
            {
                DSProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return DSProperty;
        }
    }
}
