using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace BUSINESS.DAL
{
    public class BCOProgramDAL
    {
        public static long InsertBCOProgram(BCOProgramType ProgramType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BCOProgramType_Insert");

            db.AddInParameter(dbCommand, "@Name", DbType.String, ProgramType.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, ProgramType.Description);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ProgramType.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, ProgramType.CreatedBy);


            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertProgramType", "ProgramTypeDAL", ex.Message);
            }
            return saved;
        }
        public static List<BCOProgramType> GetProgramType(BCOProgramType objEntity)
        {
            var objReturn = new List<BCOProgramType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BCOProgramType_Get");

            if (objEntity.BCOProgramId > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, objEntity.BCOProgramId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new BCOProgramType
                        {
                            BCOProgramId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Description=DataParser.GetSafeString(dataReader,"Description",string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProgramType", "ProgramTypeDAL", ex.Message);
            }
            return objReturn;
        }
        public static long UpdateProgramType(BCOProgramType ProgramType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BCOProgramType_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, ProgramType.BCOProgramId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, ProgramType.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, ProgramType.Description);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ProgramType.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ProgramType.UpdatedBy);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateProgramType", "UpdateProgramType", ex.Message);
            }
            return saved;
        }
    }
}