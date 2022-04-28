using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class MobileDeviceDAL
    {
        #region Variables, Properties & Objects

        private readonly Database _db;
        private readonly LogDAL _logger;

        #endregion

        #region Constructor

        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public MobileDeviceDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #endregion
      
        #region Get Data Operations
        /// <summary>
        /// Get MobileDevice based on Status
        /// </summary>
        /// <param name="mDevice"></param>
        /// <returns></returns>
        public List<MobileDeviceEntity> GetMobileDevice(MobileDeviceEntity mDevice)
        {
            var list = new List<MobileDeviceEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("mob.UC_X_Devices_get");
            if (mDevice.Status != null)
                _db.AddInParameter(dbCommand, "@Status", DbType.String, mDevice.Status);

            if (mDevice.DeviceID != 0)
                _db.AddInParameter(dbCommand, "@DeviceID", DbType.String, mDevice.DeviceID);

            if (mDevice.SearchText != null)
                _db.AddInParameter(dbCommand, "@Search", DbType.String, mDevice.SearchText);

            try
            {
                using (IDataReader reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new MobileDeviceEntity();

                        data.UDID = DataParser.GetSafeString(reader, "UDID", string.Empty);
                        data.DeviceID = DataParser.GetSafeLong(reader, "DeviceID", 0);
                        data.Status = DataParser.GetSafeString(reader, "Status", string.Empty);
                        data.DeviceName = DataParser.GetSafeString(reader, "DeviceName", string.Empty);
                        data.DeviceDescription = DataParser.GetSafeString(reader, "DeviceDesc", string.Empty);
                        data.DeviceTypeID = DataParser.GetSafeLong(reader, "DeviceType", 0);
                        data.DeviceOwnershipID = DataParser.GetSafeLong(reader, "DeviceOwnershipID", 0);
                        data.Added = DataParser.GetSafeDateTime(reader, "Added", DateTime.MinValue);
                        data.LastLoginDate = DataParser.GetSafeDateTime(reader, "LastLoginDate", DateTime.MinValue);
                        if (string.IsNullOrEmpty(data.DeviceName)) data.DeviceName = "(empty)";
                        list.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("MobileDeviceDAL", "GetMobileDevice", ex);
            }

            return list;
        }


        public List<UC_X_DeviceOwnership> GetAllActive_UC_X_DeviceOwnership()
        {
            var list = new List<UC_X_DeviceOwnership>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("mob.UC_X_DeviceOwnership_get");
            try
            {
                using (IDataReader reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new UC_X_DeviceOwnership();

                        data.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        data.Name = DataParser.GetSafeString(reader, "Name", string.Empty);
                        list.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("MobileDeviceDAL", "Get_UC_X_DeviceOwnership", ex);
            }

            return list;
        }
        public List<UC_X_DeviceType> GetAllActive_UC_X_DeviceType()
        {
            var list = new List<UC_X_DeviceType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("mob.UC_X_DeviceType_get");
            try
            {
                using (IDataReader reader = _db.ExecuteReader(dbCommand))
                { 
                while (reader.Read())
                {
                    var data = new UC_X_DeviceType();

                    data.ID = DataParser.GetSafeLong(reader, "DeviceTypeId", 0);
                    data.Name = DataParser.GetSafeString(reader, "DeviceType", string.Empty);
                    list.Add(data);
                }

                reader.Close();
            }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("MobileDeviceDAL", "Get_UC_X_DeviceOwnership", ex);
            }

            return list;
        }
        public DataSet GetByDeviceID_UC_L_ActionLog(long DeviceID)
        {
            var _ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = _db.GetStoredProcCommand("mob.UC_L_ActionLog_getbydeviceid");
            _db.AddInParameter(dbCommand, "@DeviceID", DbType.Int64, DeviceID);
            try
            {
                _ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("MobileDeviceDAL", "GetByDeviceID_UC_L_ActionLog", ex);
            }

            return _ds;
        }

        #endregion 

        #region To Update Mobile Device
        public long UpdateMobileDevice(MobileDeviceEntity mDevice)
        {
            long deviceId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("mob.UC_X_Devices_upd");
            db.AddInParameter(dbCommand, "@DeviceId", DbType.Int64, mDevice.DeviceID);
            db.AddInParameter(dbCommand, "@Status", DbType.String, mDevice.Status);
            db.AddInParameter(dbCommand, "@DeviceName", DbType.String, mDevice.DeviceName);
            db.AddInParameter(dbCommand, "@DeviceDesc", DbType.String, mDevice.DeviceDescription);
            db.AddInParameter(dbCommand, "@DeviceType", DbType.Int64, mDevice.DeviceTypeID);
            db.AddInParameter(dbCommand, "@DeviceOwnershipID", DbType.Int64, mDevice.DeviceOwnershipID);
            try
            {
                deviceId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
             catch (Exception ex)
             {
                 _logger.InsertLog("MobileDeviceDAL", "UpdateMobileDevice", ex);
             }
             return deviceId;
        }
        #endregion


    }
}


