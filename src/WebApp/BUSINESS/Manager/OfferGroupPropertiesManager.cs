using System.Collections.Generic;
using BUSINESS.DAL;
using Entity;
using BUSINESS.Interfaces;
using System.Linq;

namespace BUSINESS.Manager
{
    public class PropertyGroupManager
    {
        #region Private variables
        /// <summary>
        /// The property group dal{CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C}
        /// </summary>
        private readonly IPropertyGroupDal _propertyGroupDal = null;
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyGroupManager" /> class.
        /// </summary>
        public PropertyGroupManager()
        {
            _propertyGroupDal = new PropertyGroupDal();
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyGroupManager" /> class.
        /// </summary>
        /// <param name="propertyGroupDal">The property group dal.</param>
        public PropertyGroupManager(IPropertyGroupDal propertyGroupDal)
        {
            _propertyGroupDal = propertyGroupDal;
        }

        #endregion

        #region Methods
        /// <summary>
        /// Gets the property groups.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <param name="loadproperties">if set to <c>true</c> [loadproperties].</param>
        /// <returns></returns>
        public List<PropertyGroup> GetPropertyGroups(PropertyGroup objEntity, bool loadproperties)
        {
            return PropertyGroupDal.GetPropertyGroups(objEntity, loadproperties);
        }

        /// <summary>
        /// Inserts the property group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertPropertyGroup(PropertyGroup objEntity)
        {
            return PropertyGroupDal.InsertPropertyGroup(objEntity);
        }

        /// <summary>
        /// Updates the property group.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdatePropertyGroup(PropertyGroup objEntity)
        {
            return PropertyGroupDal.UpdatePropertyGroup(objEntity);
        }

        /// <summary>
        /// Inserts the property group property.
        /// </summary>
        /// <param name="propertyGroupId">The property group identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        public void InsertPropertyGroupProperty(long propertyGroupId, string propertyIDs)
        {
            PropertyGroupDal.InsertPropertyGroupProperty(propertyGroupId, propertyIDs);
        }

        /// <summary>
        /// Gets the sorted properties for offer.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <returns></returns>
        public List<long> GetSortedPropertiesForOffer(long offerMasterId)
        {
            List<long> properties = new List<long>();
            List<Property> offerProperties = _propertyGroupDal.GetPropertiesAssociatedWithOffer(offerMasterId);
            if (offerProperties != null && offerProperties.Count > 0)
            {
                offerProperties.ForEach(s => properties.Add(s.PropertyId));
            }
            return properties;
        }
        #endregion
    }
}
