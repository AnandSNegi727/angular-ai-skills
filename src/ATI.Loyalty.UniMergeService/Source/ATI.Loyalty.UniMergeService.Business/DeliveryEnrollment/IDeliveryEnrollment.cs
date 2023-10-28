using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.UniMergeService.Business.DeliveryEnrollment
{
    public interface IDeliveryEnrollment
    {
        /// <summary>
        /// Pushes the player.
        /// </summary>
        /// <param name="isEnrollment">if set to <c>true</c> [is enrollment].</param>
        /// <param name="isExclusionMessage">if set to true then message will be published in exclusion queue</param>
        void PushPlayer(bool isEnrollment = false, bool isExclusionMessage = false);
    }
}
