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
    public interface ISoftwareVersionDAL
    {
        /// <summary>
        /// Gets the software versions.
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns></returns>
        DataSet GetSoftwareVersions();

    }
}
