using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Entity;

namespace BUSINESS.Interfaces
{
    public interface ITripConfigDal
    {
        
        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns></returns>
        List<TripEvents> GetEvents();

        /// <summary>
        /// Inserts the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        long InsertTrip(TripConfiguration tripConfig);

        /// <summary>
        /// Updates the trip.
        /// </summary>
        /// <param name="tripConfig">The trip configuration.</param>
        /// <returns></returns>
        long UpdateTrip(TripConfiguration tripConfig);

        long InsertTripType(TripType tripType);

        long InsertTripPropertyGroup(TripPropertyGroup tripPropertyGroup);

        List<TripType> GetTripTypeById(long Id);
        List<TripPropertyGroup> GetTripPropertyGroupById(long Id);
    }
}
