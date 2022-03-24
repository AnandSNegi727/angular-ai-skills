using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QuickMerge.Wrappers
{
    public interface IPropertyUtilsWrapper
    {
        /// <summary>
        /// Determines whether [is ati property] [the specified propery identifier].
        /// </summary>
        /// <param name="properyId">The propery identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is ati property] [the specified propery identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsATIProperty(long properyId);

    }
}
