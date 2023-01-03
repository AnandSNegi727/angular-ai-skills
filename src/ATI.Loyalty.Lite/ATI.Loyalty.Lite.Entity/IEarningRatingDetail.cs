using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Shared.BusinessObjects.Univ;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// Interface IEarningRatingDetail
    /// </summary>
    public interface IEarningRatingDetail
    {
        /// <summary>
        /// Gets or sets the type.
        /// This Type is being used to decide UI element to update in xaml.cs
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        RatingType Type { get; set; }
    }
}
