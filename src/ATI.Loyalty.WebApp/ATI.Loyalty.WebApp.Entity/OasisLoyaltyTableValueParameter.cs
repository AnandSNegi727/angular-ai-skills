using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using HA.HALo.WebApp.Entity;
using Microsoft.SqlServer.Server;

namespace Entity
{
    /// <summary>
    /// Class OasisLoyaltyTableValueParameter.
    /// </summary>
    /// <typeparam name="U"></typeparam>
    /// <seealso cref="System.Collections.Generic.List{U}" />
    /// <seealso cref="System.Collections.Generic.IEnumerable{Microsoft.SqlServer.Server.SqlDataRecord}" />
    public class OasisLoyaltyTableValueParameter<U> : List<U>, IEnumerable<SqlDataRecord> where U : class
    {
        #region Public Properties

        /// <summary>
        /// Gets the name of the TVP.
        /// </summary>
        /// <value>The name of the TVP.</value>
        public string TVPName { get; private set; }

        #endregion

        #region Constants

        /// <summary>
        /// The program participant type
        /// </summary>
        private const string ProgramParticipantType = "ProgramParticipantType";

        /// <summary>
        /// The is active
        /// </summary>
        private const string IsActive = "IsActive";

        /// <summary>
        /// The earner
        /// </summary>
        private const string EARNER = "EARNER";

        /// <summary>
        /// The redeemer
        /// </summary>
        private const string REDEEMER = "REDEEMER";

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="OasisLoyaltyTableValueParameter{T}" /> class.
        /// </summary>
        /// <param name="tvpName">Name of the TVP.</param>
        public OasisLoyaltyTableValueParameter(string tvpName)
        {
            this.TVPName = tvpName;
        }

        #region Public Methods


        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.</returns>
        IEnumerator<SqlDataRecord> IEnumerable<SqlDataRecord>.GetEnumerator()
        {
            if (typeof(U).FullName.Equals(typeof(PlayerInfo).FullName) && !string.IsNullOrWhiteSpace(this.TVPName))
            {
                if (TVPName.Equals(GlobalConstants.CorporateRewardFilteredPlayerTVP))
                {
                    return this.GetCorporateRewardFilteredPlayerEnumerator(this as List<PlayerInfo>);
                }
                else if (TVPName.Equals(GlobalConstants.PlayerCorporateRewardInfoTVP))
                {
                    return this.GetPlayerCorporateRewardInfoEnumerator(this as List<PlayerInfo>);
                }
            }
            else if (typeof(U).FullName.Equals(typeof(ADGroupID_TVP).FullName) && !string.IsNullOrWhiteSpace(this.TVPName) && TVPName.Equals(GlobalConstants.ADGroupIDs_TVP))
            {
                return this.GetADGroupIdEnumerator(this as List<ADGroupID_TVP>);
            }
            else if (typeof(U).FullName.Equals(typeof(ExpenseRevenue).FullName) && !string.IsNullOrWhiteSpace(this.TVPName) && TVPName.Equals(GlobalConstants.ProfitabilityDataPointStatus_TVP))
            {
                return this.GetProfitabilityDataPointStatusEnumerator(this as List<ExpenseRevenue>);
            }
            else if (typeof(U).FullName.Equals(typeof(ProfitabilityDataPointBucketViewMap).FullName) && !string.IsNullOrWhiteSpace(this.TVPName) && TVPName.Equals(GlobalConstants.ProfitabilityDataPointBuckets_TVP))
            {
                return this.GetProfitabilityDataPointBucketsEnumerator(this as List<ProfitabilityDataPointBucketViewMap>);
            }

            return null;
        }

        /// <summary>
        /// Populates the input parameter.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parameterName">Name of the parameter.</param>
        /// <param name="collection">The collection.</param>
        /// <returns>SqlParameter.</returns>
        public SqlParameter PopulateInputParameter<T>(string parameterName, IEnumerable<U> collection) where T : U
        {
            SqlParameter p = new SqlParameter(parameterName, this);
            p.SqlDbType = SqlDbType.Structured;
            p.TypeName = this.TVPName;
            return p;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the corporate reward filtered player enumerator.
        /// </summary>
        /// <param name="players">The players.</param>
        /// <returns>IEnumerator&lt;SqlDataRecord&gt;.</returns>
        private IEnumerator<SqlDataRecord> GetCorporateRewardFilteredPlayerEnumerator(List<PlayerInfo> players)
        {
            SqlDataRecord ret = new SqlDataRecord(
                new SqlMetaData(GlobalConstants.UniversalPlayerId, SqlDbType.NVarChar, 25),
                new SqlMetaData(GlobalConstants.IsEarner, SqlDbType.Bit),
                new SqlMetaData(GlobalConstants.IsRedeemer, SqlDbType.Bit)
                );

            foreach (PlayerInfo data in players)
            {
                ret.SetSqlString(0, data.UniversalPlayerId);
                ret.SetBoolean(1, data.IsEarner);
                ret.SetBoolean(2, data.IsRedeemer);
                yield return ret;
            }
        }

        /// <summary>
        /// Gets the player corporate reward bulk information enumerator.
        /// </summary>
        /// <param name="players">The players.</param>
        /// <returns>IEnumerator&lt;SqlDataRecord&gt;.</returns>
        private IEnumerator<SqlDataRecord> GetPlayerCorporateRewardInfoEnumerator(List<PlayerInfo> players)
        {
            SqlDataRecord ret = new SqlDataRecord(
                new SqlMetaData(GlobalConstants.UniversalPlayerId, SqlDbType.NVarChar, 25),
                new SqlMetaData(ProgramParticipantType, SqlDbType.VarChar, 10),
                new SqlMetaData(IsActive, SqlDbType.Bit)
                );

            foreach (PlayerInfo data in players)
            {
                if (data.IsEarner)
                {
                    ret.SetSqlString(0, data.UniversalPlayerId);
                    ret.SetSqlString(1, EARNER);
                    ret.SetBoolean(2, data.IsActive);
                    yield return ret;
                }

                if (data.IsRedeemer)
                {
                    ret.SetSqlString(0, data.UniversalPlayerId);
                    ret.SetSqlString(1, REDEEMER);
                    ret.SetBoolean(2, data.IsActive);
                    yield return ret;
                }
            }
        }

        /// <summary>
        /// Enumerator for ADGroupID_TVP
        /// </summary>
        /// <param name="adGroupIds"></param>
        /// <returns></returns>
        private IEnumerator<SqlDataRecord> GetADGroupIdEnumerator(List<ADGroupID_TVP> adGroupIds)
        {
            SqlDataRecord ret = new SqlDataRecord(
                new SqlMetaData(GlobalConstants.ADGroupID, SqlDbType.BigInt)
                );

            foreach (ADGroupID_TVP data in adGroupIds)
            {
                ret.SetInt64(0, data.ADGroupID);
                yield return ret;
            }
        }

        /// <summary>
        /// Gets Profitability Data-Point Status Enumerator
        /// </summary>
        /// <param name="expenseRevenues"></param>
        /// <returns></returns>
        private IEnumerator<SqlDataRecord> GetProfitabilityDataPointStatusEnumerator(List<ExpenseRevenue> expenseRevenues)
        {
            SqlDataRecord ret = new SqlDataRecord(
                new SqlMetaData("ProfitabilityDataPointID", SqlDbType.TinyInt),
                new SqlMetaData("Active", SqlDbType.Bit)
                );

            foreach (ExpenseRevenue data in expenseRevenues)
            {
                ret.SetByte(0, data.ID);
                ret.SetBoolean(1, data.Active);
                yield return ret;
            }
        }

        /// <summary>
        /// Gets Profitability Data-Point Buckets Enumerator
        /// </summary>
        /// <param name="dataPointBucketViewMaps"></param>
        /// <returns></returns>
        private IEnumerator<SqlDataRecord> GetProfitabilityDataPointBucketsEnumerator(List<ProfitabilityDataPointBucketViewMap> dataPointBucketViewMaps)
        {
            SqlDataRecord ret = new SqlDataRecord(
                new SqlMetaData("ProfitabilityDataPointID", SqlDbType.TinyInt),
                new SqlMetaData("BucketViewID", SqlDbType.SmallInt)
                );

            foreach (ProfitabilityDataPointBucketViewMap data in dataPointBucketViewMaps)
            {
                ret.SetByte(0, data.DataPointID);
                foreach (short bucketViewId in data.BucketViewIDCollection)
                {
                    ret.SetInt16(1, bucketViewId);
                    yield return ret;
                }
            }
        }

        #endregion
    }
}
