using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;

namespace BUSINESS.Manager
{
    public class ExcessiveCoinRatingManager
    {
        #region Variable Declaration
        private readonly IExcessiveCoinRatingDAL _excessiveCoinDal;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExcessiveCoinRatingManager"/> class.
        /// </summary>
        public ExcessiveCoinRatingManager()
        {
            _excessiveCoinDal = new ExcessiveCoinRatingDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventBlockManager"/> class.
        /// </summary>
        /// <param name="eventBlockDal">The event block dal.</param>
        public ExcessiveCoinRatingManager(IExcessiveCoinRatingDAL eventBlockDal)
        {
            _excessiveCoinDal = eventBlockDal;
        }
        #endregion

        #region Get All Excessive Coin 
        /// <summary>
        /// Gets all excessive coin.
        /// </summary>
        /// <param name="top">The top.</param>
        /// <param name="skip">The skip.</param>
        /// <returns></returns>
        public List<UC_PL_RatingSlotGameException> GetAllExcessiveCoin(int top, int skip, string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate, int? PropertyId = null, string MachineId = null, string Status = null)
        {
            List<UC_PL_RatingSlotGameException> lstexception = _excessiveCoinDal.GetAllExcessiveCoin(top, skip, UniversalPlayerID, StartDate, EndDate, PropertyId, MachineId, Status);

            return lstexception;
        }
        #endregion

        #region Get All Exception Rating 
        public List<UC_PL_RatingSlotGameException> GetAllExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate)
        {
            List<UC_PL_RatingSlotGameException> lstexception = _excessiveCoinDal.GetAllExceptionRating(UniversalPlayerID, StartDate, EndDate);

            return lstexception;
        }
        #endregion

        #region Get All Ignored Exception Rating 
        /// <summary>
        /// Gets all ignored exception rating.
        /// </summary>
        /// <returns></returns>
        public List<UC_PL_RatingSlotGameException> GetAllIgnoredExceptionRating(string UniversalPlayerID, DateTime? StartDate, DateTime? EndDate)
        {
            List<UC_PL_RatingSlotGameException> lstexception = _excessiveCoinDal.GetAllIgnoredExceptionRating(UniversalPlayerID, StartDate, EndDate);
            return lstexception;
        }
        #endregion
        #region Get All Exception Rating By Key
        public DataSet BindRatingExceptionCoinByKey(long RatingID)
        {
            DataSet lstexception = _excessiveCoinDal.BindRatingExceptionCoinByKey(RatingID);

            return lstexception;
        }
        #endregion

        #region Update Status

        public DataSet UpdateExceptionStatus(DataTable RatingIDs, string Status, string Createdby)
        {
            DataSet lstexception = _excessiveCoinDal.UpdateExceptionStatus(RatingIDs, Status, Createdby);

            return lstexception;
        }

        public int IgnoreExceptionStatus(DataTable RatingIDs, string Status, string Createdby)
        {
            return ExcessiveCoinRatingDAL.IgnoreExceptionStatus(RatingIDs, Status, Createdby);
        }

            #endregion

            public DataTable EmptyTable()
        {
            // Here we create a DataTable with four columns.
            DataTable table = new DataTable();
            table.Columns.Add("RatingID", typeof(long));
            table.Columns.Add("MachineID", typeof(string));
            table.Columns.Add("StartDateTime", typeof(string));
            table.Columns.Add("EndDateTime", typeof(string));
            table.Columns.Add("TimePlayed", typeof(string));
            table.Columns.Add("DenomID", typeof(string));
            table.Columns.Add("GameID", typeof(string));
            table.Columns.Add("GameType", typeof(string));
            table.Columns.Add("CrdeitsWagened", typeof(string));
            table.Columns.Add("CreditsWon", typeof(string));
            table.Columns.Add("SlotActualwin", typeof(string));
            table.Columns.Add("SlotTheoWin", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("JackpotsWon", typeof(string));
            table.Columns.Add("CreatedBy", typeof(string));
            table.Columns.Add("CreatedDate", typeof(string));
            table.Columns.Add("OldRatingID", typeof(string));
            table.Columns.Add("UniversalPlayerID", typeof(string));
            table.Columns.Add("PropertyName", typeof(string));


            table.Rows.Add(1, "", "", "", "", "", "", "", "", "", "", "", "", "", "", string.Empty, string.Empty, string.Empty);
            return table;
        }


    }
}
