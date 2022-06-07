using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class PropertyPlayManager
    {
        #region private variables
        /// <summary>
        /// The property play dal
        /// </summary>
        private readonly IPropertyPlayDAL _propertyPlayDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyPlayManager" /> class.
        /// </summary>
        public PropertyPlayManager()
        {
            _propertyPlayDAL = new PropertyPlayDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyPlayManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public PropertyPlayManager(IPropertyPlayDAL _dbop)
        {
            _propertyPlayDAL = _dbop;
        }
        #endregion
        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyPlay(long PlayerId)
        {
            DataSet dsPropertyPlay = _propertyPlayDAL.GetPropertyPlay(PlayerId);
            return dsPropertyPlay;
        }

        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode)
        {
            return _propertyPlayDAL.ValidatePropertyConfig(StrPropertyList, lnPlayerId, StrConfigCode);
        }
    }
}
