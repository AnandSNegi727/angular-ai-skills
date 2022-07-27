using ATI.Loyalty.Rewards.DAL;
using BUSINESS.DAL;
using Entity;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BUSINESS.Manager
{
    public class TerminalOfferManager
    {
        #region Terminals

        public List<Terminal> GetAllTerminals(string propertyIDs)
        {
            return TerminalOfferDAL.GetTerminals(propertyIDs);
        }

        public bool IsExistsPOSTerminalId(string POSTerminalId, long PropertyID)
        {
            return TerminalOfferDAL.IsExistsPOSTerminalId(POSTerminalId, PropertyID);
        }

        public long InsertTerminal(Terminal terminal)
        {
            return TerminalOfferDAL.InsertTerminal(terminal);
        }

        public long UpdateTerminal(Terminal terminal)
        {
            var result = TerminalOfferDAL.UpdateTerminal(terminal);
            if (result.Equals(1))
            {
                result = terminal.TerminalID;
            }

            return result;
        }

        public long DeleteTerminal(Terminal terminal)
        {
            return TerminalOfferDAL.DeleteTerminal(terminal);
        }

        public DataSet GetTerminalbyID(long terminalID)
        {
            return TerminalOfferDAL.GetTerminalbyID(terminalID);
        }

        #endregion

        #region Terminal Groups

        public List<LookupInfo> GetPropertyList(string PropertyIDs)
        {
            return TerminalOfferDAL.GetPropertyList(PropertyIDs);
        }

        public List<TerminalGroup> GetTerminalGroupListData(long? TerminalGroupID, string PropertyID)
        {
            return TerminalOfferDAL.GetTerminalGroupListData(TerminalGroupID, PropertyID);
        }

        public List<Terminal> GetActiveTerminals(long? propertyID, string propertyIDs)
        {
            List<Terminal> listTerminal = new List<Terminal>();
            listTerminal = TerminalOfferDAL.GetTerminals(propertyIDs).Where(x => x.Active == true).ToList();
            listTerminal = listTerminal.FindAll(x => x.PropertyID == propertyID);

            return listTerminal;
        }

        public List<Terminal> GetTerminalGroupsByID(long? terminalGroupID, long? propertyID)
        {
            return TerminalOfferDAL.GetTerminalGroupsByID(terminalGroupID, propertyID);
        }

        public long InsertTerminalGroups(TerminalGroup terminalGroup)
        {
            return TerminalOfferDAL.InsertTerminalGroups(terminalGroup);
        }

        public long UpdateTerminalGroups(TerminalGroup terminalGroup)
        {
            return TerminalOfferDAL.UpdateTerminalGroups(terminalGroup);
        }

        #endregion

        #region Terminal Offer Mapping

        public List<LookupInfo> GetActiveOffers()
        {
            return TerminalOfferDAL.GetActiveOffers();
        }

        public List<LookupInfo> GetActiveOffersByPropertyId(long propertyId)
        {
            return TerminalOfferDAL.GetActiveOffersByPropertyId(propertyId);
        }
        public List<TerminalGroup> GetTerminalOfferGroupsByID(long terminalOfrID, long propertyId, bool? isPropertyGroup = null)
        {
            return TerminalOfferDAL.GetTerminalOfferGroupsByID(terminalOfrID, propertyId, isPropertyGroup);
        }

        public List<TerminalGroup> GetActiveTerminalGroupListData(string PropertyID, bool? isPropertyGroup = null)
        {
            return TerminalOfferDAL.GetTerminalGroupListData(null, PropertyID, isPropertyGroup).Where(x => x.Active == true).ToList();
        }

        public long InsertOfferTerminalGroups(OfferTerminalGroupXRef terminalOfrGroup)
        {
            return TerminalOfferDAL.InsertOfferTerminalGroups(terminalOfrGroup);
        }

        public List<TerminalGroup> GetTerminalGroupsByPropertyID(long PropertyID)
        {
            return TerminalOfferDAL.GetTerminalGroupsByPropertyID(PropertyID);
        }

        public List<OfferGroup> GetActiveOfferGroupListData(long TerminalGroupID, long PropertyID)
        {
            return TerminalOfferDAL.GetActiveOfferGroupListData(TerminalGroupID, PropertyID);
        }

        public long InsertTerminalOfferGroups(OfferGroupXRef offerGroup)
        {
            return TerminalOfferDAL.InsertTerminalOfferGroups(offerGroup);
        }

        public List<OfferGroup> GetOfferGroupListData(string PropertyID)
        {
            return TerminalOfferDAL.GetOfferGroupListData(null, PropertyID).Where(x => x.Active == true).ToList();
        }
        #endregion
    }
}
