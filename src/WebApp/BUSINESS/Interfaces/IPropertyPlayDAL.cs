using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPropertyPlayDAL
    {
        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetPropertyPlay(long PlayerId);
        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns></returns>
        bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode);

    }
}
