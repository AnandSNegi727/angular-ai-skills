using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.DAL.Interface
{
    public interface IProfitabilityDAL
    {
        /// <summary>
        /// Gets Profitability Detail For Tour
        /// </summary>
        /// <param name="tourID"></param>
        /// <returns></returns>
        ProfitabilityDetails GetProfitabilityDetailForTour(long tourID);
        /// <summary>
        /// Updates Profitability Configuration
        /// </summary>
        /// <param name="configurationData"></param>
        /// <returns></returns>
        bool UpdateProfitabilityConfiguration(ProfitabilityConfigurationData configurationData);
    }
}
