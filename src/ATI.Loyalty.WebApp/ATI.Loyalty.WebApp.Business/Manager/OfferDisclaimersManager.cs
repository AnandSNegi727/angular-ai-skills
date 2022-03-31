using System.Collections.Generic;
using BUSINESS.DAL;
using Entity;
using System.Data;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    /// <summary>
    /// 
    /// </summary>
    public class OfferDisclaimersManager
    {

        #region Private Variable
        /// <summary>
        /// The campaign management dal
        /// </summary>
        private readonly ICampaignManagementDAL _campaignManagementDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignManagementManager" /> class.
        /// </summary>
        public OfferDisclaimersManager()
        {
            _campaignManagementDAL = new CampaignManagementDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignManagementManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public OfferDisclaimersManager(ICampaignManagementDAL _dbop)
        {
            _campaignManagementDAL = _dbop;
        }
        #endregion

        /// <summary>
        /// Gets the offer disclaimer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferDisclaimer> GetOfferDisclaimer(OfferDisclaimer objEntity)
        {
            return OfferDisclaimersDal.GetOfferDisclaimer(objEntity);
        }

        /// <summary>
        /// Inserts the offer disclaimer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertOfferDisclaimer(OfferDisclaimer objEntity)
        {
            return OfferDisclaimersDal.InsertOfferDisclaimer(objEntity);
        }

        /// <summary>
        /// Updates the offer disclaimer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateOfferDisclaimer(OfferDisclaimer objEntity)
        {
            return OfferDisclaimersDal.UpdateOfferDisclaimer(objEntity);
        }

        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferType> GetOfferType(OfferType objEntity)
        {
            OfferTypeManager offerTypeMgr = new OfferTypeManager();
            return offerTypeMgr.GetOfferType(objEntity);
        }

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public List<OfferSubType> GetOfferSubType(OfferSubType objEntity)
        {
            OfferTypeManager offerTypeMgr = new OfferTypeManager();
            return offerTypeMgr.GetOfferSubType(objEntity);
        }

        /// <summary>
        /// Gets the disclaimers properties.
        /// </summary>
        /// <param name="DisclaimerId">The disclaimer identifier.</param>
        /// <returns></returns>
        public List<OfferProperty> GetDisclaimersProperties(long? DisclaimerId)
        {
            return _campaignManagementDAL.GetPropAndPropGroup(null, DisclaimerId);
        }

        /// <summary>
        /// Gets the disclaimer variables.
        /// </summary>
        /// <param name="objDisclaimerVariables">The object disclaimer variables.</param>
        /// <returns></returns>
        public List<DisclaimerVariables> GetDisclaimerVariables(DisclaimerVariables objDisclaimerVariables)
        {
            return _campaignManagementDAL.GetDisclaimerVariables(objDisclaimerVariables);
        }

        /// <summary>
        /// Gets the active offer disclaimer.
        /// </summary>
        /// <param name="DisclaimerId">The disclaimer identifier.</param>
        /// <returns></returns>
        public DataSet GetActiveOfferDisclaimer(long DisclaimerId)
        {
            return OfferDisclaimersDal.GetActiveOfferDisclaimer(DisclaimerId);
        }

    }
}
