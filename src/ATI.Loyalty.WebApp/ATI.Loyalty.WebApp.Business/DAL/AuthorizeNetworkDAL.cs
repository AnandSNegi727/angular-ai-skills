using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class AuthorizeNetworkDAL
    {

        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public AuthorizeNetworkDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations
        public List<AuthorizeNetwork> GetAuthorizeNetwork(long NetworkID)
        {
            List<AuthorizeNetwork> networks = null;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("MOB.UC_X_Networks_GetAll");
                if(NetworkID > 0)
                    _db.AddInParameter(dbCommand, "@NetworkId", DbType.Int64, NetworkID);

                DataSet ds = _db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables != null && ds.Tables[0].Rows.Count > 0)
                {
                    networks = new List<AuthorizeNetwork>();
                    foreach (DataRow drow in ds.Tables[0].Rows)
                    {
                        networks.Add(new AuthorizeNetwork { 
                            Active=Convert.ToBoolean(drow["ActiveFlag"]),
                            NetworkAddress = drow["NetworkAddress"].ToString(),
                            NetworkDescription = drow["NetworkDescription"].ToString(),
                            NetworkId = Convert.ToInt64(drow["NetworkId"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AuthorizeNetworkDAL", "GetAuthorizeNetwork", ex);
            }
            return networks;
        }
        #endregion


        #region Insert/Update/Delete Operations
        public int AuthorizeNetwork_Insert(AuthorizeNetwork network)
        {
            int result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("MOB.UC_X_Networks_ins");
                _db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, network.Active);
                _db.AddInParameter(dbCommand, "@NetworkDescription", DbType.String, network.NetworkDescription);
                _db.AddInParameter(dbCommand, "@NetworkAddress", DbType.String, network.NetworkAddress);
                _db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, network.TransactionBy);
                 result= _db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AuthorizeNetworkDAL", "AuthorizeNetwork_Insert", ex);
                throw;
            }
            return result;
        }

        public int AuthorizeNetwork_Update(AuthorizeNetwork network)
        {
            int result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("MOB.UC_X_Networks_upd");
                _db.AddInParameter(dbCommand, "@NetworkId", DbType.Int64, network.NetworkId);
                _db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, network.Active);
                _db.AddInParameter(dbCommand, "@NetworkDescription", DbType.String, network.NetworkDescription);
                _db.AddInParameter(dbCommand, "@NetworkAddress", DbType.String, network.NetworkAddress);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, network.TransactionBy);
                result = _db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AuthorizeNetworkDAL", "AuthorizeNetwork_Update", ex);
                throw;
            }
            return result;
        }

        public int AuthorizeNetwork_Delete(AuthorizeNetwork network)
        {
            int result = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("MOB.UC_X_Networks_del");
                _db.AddInParameter(dbCommand, "@NetworkId", DbType.Int64, network.NetworkId);
                _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, network.TransactionBy);
                result = _db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("AuthorizeNetworkDAL", "AuthorizeNetwork_Delete", ex);
                throw;
            }
            return result;
        }


        #endregion
    }
}
