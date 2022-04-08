using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using BUSINESS.DAL;
using System.Data;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    public class TripConfigManager
    {
        #region private variables
        private readonly ITripConfigDal _dbtcpDal = null;
        #endregion

        #region constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="TripConfigManager"/> class.
        /// </summary>
        public TripConfigManager()
        {
            _dbtcpDal = new TripConfigDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TripConfigManager"/> class.
        /// </summary>
        /// <param name="dbtcpDal">The DBTCP dal.</param>
        public TripConfigManager(ITripConfigDal dbtcpDal)
        {
            _dbtcpDal = dbtcpDal;
        }
        #endregion

        /// <summary>
        /// Gets the trip details by identifier.
        /// </summary>
        /// <param name="tripId">The trip identifier.</param>
        /// <returns></returns>
        public TripConfiguration GetTripDetailsById(long tripId)
        {
            return _dbtcpDal.GetTripDetailsById(tripId);
        }

        /// <summary>
        /// Gets the trips configuration.
        /// </summary>
        /// <returns></returns>
        public List<TripConfiguration> GetTripsConfiguration()
        {
            return _dbtcpDal.GetTripsConfiguration();
        }

        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns></returns>
        public List<TripEvents> GetEvents()
        {
            return _dbtcpDal.GetEvents();
        }

        /// <summary>
        /// Inserts the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        public long InsertTrip(TripConfiguration tripConfig)
        {
            return _dbtcpDal.InsertTrip(tripConfig);
        }

        /// <summary>
        /// Updates the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        public long UpdateTrip(TripConfiguration tripConfig)
        {
            return _dbtcpDal.UpdateTrip(tripConfig);
        }

        /// <summary>
        /// Gets the trip type list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTripTypeList()
        {
            return _dbtcpDal.GetTripTypeList();
        }

        public long InsertTripType(TripType triptype)
        {
            return _dbtcpDal.InsertTripType(triptype);
        }

        public long InsertTripPropertyGroup(TripPropertyGroup tripPropertyGroup)
        {
            return _dbtcpDal.InsertTripPropertyGroup(tripPropertyGroup);
        }

        public List<TripType> GetTripTypeById(long Id)
        {
            return _dbtcpDal.GetTripTypeById(Id);
        }

        public List<TripPropertyGroup> GetTripPropertyGroupById(long Id)
        {
            return _dbtcpDal.GetTripPropertyGroupById(Id);
        }
    }
}
