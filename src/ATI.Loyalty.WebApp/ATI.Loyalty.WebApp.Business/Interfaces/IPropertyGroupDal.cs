using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IPropertyGroupDal
    {
        /// <summary>
        /// Gets the property group properties.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <returns></returns>
        List<Property> GetPropertiesAssociatedWithOffer(long offerMasterId);
    }
}
