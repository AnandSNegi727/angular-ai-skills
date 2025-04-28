using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Rewards.Data.Prize;
using System.Data;

namespace ATI.Loyalty.Rewards.DAL
{
    public class PrizeDAL
    {
        private IDbConnect _conn;
        public PrizeDAL(IDbConnectFactory conn)
        {
            _conn = conn.Create();
        }

        #region Type Lookup
        //public List<PrizeExpirationType> GetPrizeExpirationTypeList()
        //{
        //    List<PrizeExpirationType> list = new List<PrizeExpirationType>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd = _conn.CreateProcedure("FLX.usp_UC_X_PrizeExpirationType_Get");
        //        //cmd.Parameters.Add(_conn.NewParameter("ADGroupIds", DbType.String, null));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new PrizeExpirationType();
        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("ExpirationType"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //public List<ExpirationStartType> GetExpirationStartTypeList()
        //{
        //    List<ExpirationStartType> list = new List<ExpirationStartType>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd = _conn.CreateProcedure("RewardRule.usp_UC_X_ExpirationStartType_Get");
        //        //cmd.Parameters.Add(_conn.NewParameter("ADGroupIds", DbType.String, null));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new ExpirationStartType();
        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("StartType"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //public List<PrizeType> GetPrizeTypeList(long? ID)
        //{
        //    List<PrizeType> list = new List<PrizeType>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd = _conn.CreateProcedure("FLX.usp_UC_X_PrizeType_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, ID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new PrizeType();
        //                data.PrizeTypeID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("Name"));
        //                data.Description = reader.GetString(reader.GetOrdinal("Description"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //public List<RelativeExpirationPeriodType> GetRelativeExpirationPeriodTypeList()
        //{
        //    List<RelativeExpirationPeriodType> list = new List<RelativeExpirationPeriodType>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd = _conn.CreateProcedure("FLX.usp_UC_X_RelativeExpirationPeriodType_Get");

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new RelativeExpirationPeriodType();
        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("RelativePeriodType"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //public List<RollingExpirationPeriodType> GetRollingExpirationPeriodTypeList()
        //{
        //    List<RollingExpirationPeriodType> list = new List<RollingExpirationPeriodType>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd = _conn.CreateProcedure("FLX.usp_UC_X_RollingExpirationPeriodType_Get");

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new RollingExpirationPeriodType();
        //                data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("PeriodType"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //#endregion

        //#region Prize
        //public List<PrizeObject> GetPrizeList(string Name, string Description, long? PrizeTypeID, string Disclaimer, string PrizeCode)
        //{
        //    List<PrizeObject> list = new List<PrizeObject>();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_Prize_GetAll");
        //        cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, null));
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeTypeID", DbType.Int64, PrizeTypeID));
        //        cmd.Parameters.Add(_conn.NewParameter("Name", DbType.String, Name));
        //        cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, Description));
        //        cmd.Parameters.Add(_conn.NewParameter("Disclaimer", DbType.String, Disclaimer));
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeCode", DbType.String, PrizeCode));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new PrizeObject();
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.PrizeTypeID = reader.GetInt64(reader.GetOrdinal("PrizeTypeID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("Name"));
        //                data.Description = reader.GetString(reader.GetOrdinal("Description"));
        //                data.Value = reader.GetDecimal(reader.GetOrdinal("Value"));
        //                data.Disclaimer = reader.GetString(reader.GetOrdinal("Disclaimer"));
        //                data.PrizeCode = reader.GetString(reader.GetOrdinal("PrizeCode"));
        //                data.ExpirationTypeID = (ExpirationType)reader.GetInt64(reader.GetOrdinal("ExpirationType"));
        //                data.Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //                list.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return list;
        //}
        //public PrizeObject GetPrize(long PrizeID)
        //{

        //    var data = new PrizeObject();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_Prize_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, PrizeID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.PrizeTypeID = reader.GetInt64(reader.GetOrdinal("PrizeTypeID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("Name"));
        //                data.Description = reader.GetString(reader.GetOrdinal("Description"));
        //                data.Value = reader.GetDecimal(reader.GetOrdinal("Value"));
        //                data.Disclaimer = reader.GetString(reader.GetOrdinal("Disclaimer"));
        //                data.PrizeCode = reader.GetString(reader.GetOrdinal("PrizeCode"));
        //                data.ExpirationTypeID = (ExpirationType)reader.GetInt64(reader.GetOrdinal("ExpirationType"));
        //                data.Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));


        //                switch (data.ExpirationTypeID)
        //                {
        //                    case ExpirationType.Fixed:
        //                        data.FixedExpirationDetail = GetFixedExpirationDetail(PrizeID);
        //                        break;
        //                    case ExpirationType.Until:
        //                        data.UntilExpirationDetail = GetUntilExpirationDetail(PrizeID);
        //                        break;
        //                    case ExpirationType.Rolling:
        //                        data.RollingExpirationDetail = GetRollingExpirationDetail(PrizeID);
        //                        break;
        //                    case ExpirationType.Relative:
        //                        data.RelativeExpirationDetail = GetRelativeExpirationDetail(PrizeID);
        //                        break;
        //                }
        //            }

        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public PrizeObject InsUpdPrize(PrizeObject one)
        //{

        //    var data = new PrizeObject();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        if (one.PrizeID == 0)
        //        {
        //            cmd = _conn.CreateProcedure("FLX.usp_UC_X_Prize_Insert");
        //        }
        //        else
        //        {
        //            cmd = _conn.CreateProcedure("FLX.usp_UC_X_Prize_Update");
        //            cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.PrizeID));
        //        }
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeTypeID", DbType.Int64, one.PrizeTypeID));
        //        cmd.Parameters.Add(_conn.NewParameter("Name", DbType.String, one.Name));
        //        cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
        //        cmd.Parameters.Add(_conn.NewParameter("Value", DbType.Decimal, one.Value));
        //        cmd.Parameters.Add(_conn.NewParameter("Disclaimer", DbType.String, one.Disclaimer));
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeCode", DbType.String, one.PrizeCode));
        //        cmd.Parameters.Add(_conn.NewParameter("ExpirationType", DbType.Int64, one.ExpirationTypeID));
        //        cmd.Parameters.Add(_conn.NewParameter("Quantity", DbType.Int32, one.Quantity));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("ID"));
        //                data.PrizeTypeID = reader.GetInt64(reader.GetOrdinal("PrizeTypeID"));
        //                data.Name = reader.GetString(reader.GetOrdinal("Name"));
        //                data.Description = reader.GetString(reader.GetOrdinal("Description"));
        //                data.Value = reader.GetDecimal(reader.GetOrdinal("Value"));
        //                data.Disclaimer = reader.GetString(reader.GetOrdinal("Disclaimer"));
        //                data.PrizeCode = reader.GetString(reader.GetOrdinal("PrizeCode"));
        //                data.ExpirationTypeID = (ExpirationType)reader.GetInt64(reader.GetOrdinal("ExpirationType"));
        //                data.Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //                switch (data.ExpirationTypeID)
        //                {
        //                    case ExpirationType.None:
        //                        DelFixedExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRelativeExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRollingExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelUntilExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        break;
        //                    case ExpirationType.Fixed:
        //                        one.FixedExpirationDetail.PrizeID = data.PrizeID;
        //                        one.FixedExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                        data.FixedExpirationDetail = UpdFixedExpirationDetail(one.FixedExpirationDetail);
        //                        //DelFixedExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRelativeExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRollingExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelUntilExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        break;
        //                    case ExpirationType.Until:
        //                        one.UntilExpirationDetail.PrizeID = data.PrizeID;
        //                        one.UntilExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                        data.UntilExpirationDetail = UpdUntilExpirationDetail(one.UntilExpirationDetail);
        //                        DelFixedExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRelativeExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRollingExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        //DelUntilExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        break;
        //                    case ExpirationType.Rolling:
        //                        one.RollingExpirationDetail.PrizeID = data.PrizeID;
        //                        one.RollingExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                        data.RollingExpirationDetail = UpdRollingExpirationDetail(one.RollingExpirationDetail);
        //                        DelFixedExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRelativeExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        //DelRollingExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelUntilExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        break;
        //                    case ExpirationType.Relative:
        //                        one.RelativeExpirationDetail.PrizeID = data.PrizeID;
        //                        one.RelativeExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                        data.RelativeExpirationDetail = UpdRelativeExpirationDetail(one.RelativeExpirationDetail);
        //                        DelFixedExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        //DelRelativeExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelRollingExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        DelUntilExpirationDetail(data.PrizeID, one.UpdatedBy);
        //                        break;
        //                }
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        ////public void DelPrize(long PrizeID, string UpdatedBy)
        ////{
        ////    if (!_conn.IsConnected && !_conn.Connect())
        ////        return;
        ////    try
        ////    {
        ////        IDbCommand cmd;
        ////        cmd = _conn.CreateProcedure("FLX.usp_UC_X_Prize_Delete");
        ////        cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, PrizeID));
        ////        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));
        ////        cmd.ExecuteNonQuery();
        ////    }
        ////    catch (Exception)
        ////    {
        ////    }
        ////}

        //#endregion

        //#region Fixed
        //public FixedExpirationDetail GetFixedExpirationDetail(long PrizeID)
        //{

        //    var data = new FixedExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("RewardRule.usp_UC_X_FixedExpirationDetail_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.From = reader.GetDateTime(reader.GetOrdinal("From"));
        //                data.To = reader.GetDateTime(reader.GetOrdinal("To"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public FixedExpirationDetail UpdFixedExpirationDetail(FixedExpirationDetail one)
        //{

        //    var data = new FixedExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("RewardRule.usp_UC_X_FixedExpirationDetail_Update");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("From", DbType.DateTime, one.From));
        //        cmd.Parameters.Add(_conn.NewParameter("To", DbType.DateTime, one.To));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.From = reader.GetDateTime(reader.GetOrdinal("From"));
        //                data.To = reader.GetDateTime(reader.GetOrdinal("To"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //                data = InsFixedExpirationDetail(one);
        //            }
        //        }

        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public FixedExpirationDetail InsFixedExpirationDetail(FixedExpirationDetail one)
        //{

        //    var data = new FixedExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("RewardRule.usp_UC_X_FixedExpirationDetail_Insert");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("From", DbType.DateTime, one.From));
        //        cmd.Parameters.Add(_conn.NewParameter("To", DbType.DateTime, one.To));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.From = reader.GetDateTime(reader.GetOrdinal("From"));
        //                data.To = reader.GetDateTime(reader.GetOrdinal("To"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public void DelFixedExpirationDetail(long PrizeID, string UpdatedBy)
        //{
        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return;
        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("RewardRule.usp_UC_X_FixedExpirationDetail_Delete");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));
        //        cmd.ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //    }
        //}
        //#endregion

        //#region Until
        //public UntilExpirationDetail GetUntilExpirationDetail(long PrizeID)
        //{

        //    var data = new UntilExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_UntilExpirationDetail_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromStartType = reader.GetInt64(reader.GetOrdinal("From"));
        //                data.UntilDate = reader.GetDateTime(reader.GetOrdinal("UntilDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }

        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public UntilExpirationDetail UpdUntilExpirationDetail(UntilExpirationDetail one)
        //{

        //    var data = new UntilExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_UntilExpirationDetail_Update");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("From", DbType.Int64, one.FromStartType));
        //        cmd.Parameters.Add(_conn.NewParameter("UntilDate", DbType.DateTime, one.UntilDate));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromStartType = reader.GetInt64(reader.GetOrdinal("From"));
        //                data.UntilDate = reader.GetDateTime(reader.GetOrdinal("UntilDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //                data = InsUntilExpirationDetail(one);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public UntilExpirationDetail InsUntilExpirationDetail(UntilExpirationDetail one)
        //{

        //    var data = new UntilExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_UntilExpirationDetail_Insert");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("From", DbType.Int64, one.FromStartType));
        //        cmd.Parameters.Add(_conn.NewParameter("UntilDate", DbType.DateTime, one.UntilDate));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromStartType = reader.GetInt64(reader.GetOrdinal("From"));
        //                data.UntilDate = reader.GetDateTime(reader.GetOrdinal("UntilDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public void DelUntilExpirationDetail(long PrizeID, string UpdatedBy)
        //{
        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return;
        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_UntilExpirationDetail_Delete");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));
        //        cmd.ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //    }
        //}
        //#endregion

        //#region Rolling
        //public RollingExpirationDetail GetRollingExpirationDetail(long PrizeID)
        //{

        //    var data = new RollingExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RollingExpirationDetail_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.RollingValue = reader.GetInt32(reader.GetOrdinal("RollingValue"));
        //                data.RollingPeriodType = reader.GetInt64(reader.GetOrdinal("RollingPeriodType"));
        //                data.RollingStartType = reader.GetInt64(reader.GetOrdinal("RollingStartType"));
        //                data.RollingEndTime = reader.GetDateTime(reader.GetOrdinal("RollingDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }

        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public RollingExpirationDetail UpdRollingExpirationDetail(RollingExpirationDetail one)
        //{

        //    var data = new RollingExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RollingExpirationDetail_Update");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingValue", DbType.Int32, one.RollingValue));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingPeriodType", DbType.Int64, one.RollingPeriodType));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingStartType", DbType.Int64, one.RollingStartType));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingEndTime", DbType.DateTime, one.RollingEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {

        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.RollingValue = reader.GetInt32(reader.GetOrdinal("RollingValue"));
        //                data.RollingPeriodType = reader.GetInt64(reader.GetOrdinal("RollingPeriodType"));
        //                data.RollingStartType = reader.GetInt64(reader.GetOrdinal("RollingStartType"));
        //                data.RollingEndTime = reader.GetDateTime(reader.GetOrdinal("RollingDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //                data = InsRollingExpirationDetail(one);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public RollingExpirationDetail InsRollingExpirationDetail(RollingExpirationDetail one)
        //{

        //    var data = new RollingExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RollingExpirationDetail_Insert");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingValue", DbType.Int32, one.RollingValue));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingPeriodType", DbType.Int64, one.RollingPeriodType));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingStartType", DbType.Int64, one.RollingStartType));
        //        cmd.Parameters.Add(_conn.NewParameter("RollingEndTime", DbType.DateTime, one.RollingEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.RollingValue = reader.GetInt32(reader.GetOrdinal("RollingValue"));
        //                data.RollingPeriodType = reader.GetInt64(reader.GetOrdinal("RollingPeriodType"));
        //                data.RollingStartType = reader.GetInt64(reader.GetOrdinal("RollingStartType"));
        //                data.RollingEndTime = reader.GetDateTime(reader.GetOrdinal("RollingDate"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public void DelRollingExpirationDetail(long PrizeID, string UpdatedBy)
        //{
        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return;
        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RollingExpirationDetail_Delete");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));
        //        cmd.ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //    }
        //}
        //#endregion

        //#region Relative
        //public RelativeExpirationDetail GetRelativeExpirationDetail(long PrizeID)
        //{

        //    var data = new RelativeExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RelativeExpirationDetail_Get");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromValue = reader.GetInt32(reader.GetOrdinal("FromValue"));
        //                data.FromPeriod = reader.GetInt64(reader.GetOrdinal("FromPeriod"));
        //                data.FromEndTime = reader.GetDateTime(reader.GetOrdinal("FromEndTime"));
        //                data.ToValue = reader.GetInt32(reader.GetOrdinal("ToValue"));
        //                data.ToPeriod = reader.GetInt64(reader.GetOrdinal("ToPeriod"));
        //                data.ToEndTime = reader.GetDateTime(reader.GetOrdinal("ToEndTime"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public RelativeExpirationDetail UpdRelativeExpirationDetail(RelativeExpirationDetail one)
        //{

        //    var data = new RelativeExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RelativeExpirationDetail_Update");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("FromValue", DbType.Int32, one.FromValue));
        //        cmd.Parameters.Add(_conn.NewParameter("FromPeriod", DbType.Int64, one.FromPeriod));
        //        cmd.Parameters.Add(_conn.NewParameter("FromEndTime", DbType.DateTime, one.FromEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("ToValue", DbType.Int32, one.ToValue));
        //        cmd.Parameters.Add(_conn.NewParameter("ToPeriod", DbType.Int64, one.ToPeriod));
        //        cmd.Parameters.Add(_conn.NewParameter("ToEndTime", DbType.DateTime, one.ToEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {

        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromValue = reader.GetInt32(reader.GetOrdinal("FromValue"));
        //                data.FromPeriod = reader.GetInt64(reader.GetOrdinal("FromPeriod"));
        //                data.FromEndTime = reader.GetDateTime(reader.GetOrdinal("FromEndTime"));
        //                data.ToValue = reader.GetInt32(reader.GetOrdinal("ToValue"));
        //                data.ToPeriod = reader.GetInt64(reader.GetOrdinal("ToPeriod"));
        //                data.ToEndTime = reader.GetDateTime(reader.GetOrdinal("ToEndTime"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //                data = InsRelativeExpirationDetail(one);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public RelativeExpirationDetail InsRelativeExpirationDetail(RelativeExpirationDetail one)
        //{

        //    var data = new RelativeExpirationDetail();

        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return null;

        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RelativeExpirationDetail_Insert");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, one.PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("FromValue", DbType.Int32, one.FromValue));
        //        cmd.Parameters.Add(_conn.NewParameter("FromPeriod", DbType.Int64, one.FromPeriod));
        //        cmd.Parameters.Add(_conn.NewParameter("FromEndTime", DbType.DateTime, one.FromEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("ToValue", DbType.Int32, one.ToValue));
        //        cmd.Parameters.Add(_conn.NewParameter("ToPeriod", DbType.Int64, one.ToPeriod));
        //        cmd.Parameters.Add(_conn.NewParameter("ToEndTime", DbType.DateTime, one.ToEndTime));
        //        cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

        //        using (var reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                data.PrizeID = reader.GetInt64(reader.GetOrdinal("PrizeID"));
        //                data.FromValue = reader.GetInt32(reader.GetOrdinal("FromValue"));
        //                data.FromPeriod = reader.GetInt64(reader.GetOrdinal("FromPeriod"));
        //                data.FromEndTime = reader.GetDateTime(reader.GetOrdinal("FromEndTime"));
        //                data.ToValue = reader.GetInt32(reader.GetOrdinal("ToValue"));
        //                data.ToPeriod = reader.GetInt64(reader.GetOrdinal("ToPeriod"));
        //                data.ToEndTime = reader.GetDateTime(reader.GetOrdinal("ToEndTime"));
        //                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
        //            }
        //            else
        //            {
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }

        //    return data;
        //}
        //public void DelRelativeExpirationDetail(long PrizeID, string UpdatedBy)
        //{
        //    if (!_conn.IsConnected && !_conn.Connect())
        //        return;
        //    try
        //    {
        //        IDbCommand cmd;
        //        cmd = _conn.CreateProcedure("FLX.usp_UC_X_RelativeExpirationDetail_Delete");
        //        cmd.Parameters.Add(_conn.NewParameter("PrizeID", DbType.Int64, PrizeID));
        //        cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));
        //        cmd.ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //    }
        //}
        #endregion

    }
}
