using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Rewards.DAL;

namespace BUSINESS.Manager
{
    public class TerminalCompManager
    {
        #region Get Data
        public List<LookupInfo> GetPropertyList(string PropertyIDs)
        {
            return TerminalCompDAL.GetPropertyList(PropertyIDs);
        }
        public List<TerminalGroup> GetActiveTerminalGroupListData(string PropertyID, bool? isPropertyGroup = null)
        {
            return TerminalCompDAL.GetTerminalGroupListData(null, PropertyID, isPropertyGroup).Where(x => x.Active == true).ToList();
        }
        public List<TerminalGroup> GetTerminalGroupsByPropertyID(long PropertyID)
        {
            return TerminalCompDAL.GetTerminalGroupsByPropertyID(PropertyID);
        }
        public List<CompGroup> GetCompGroupListData(string propertyID)
        {
            return TerminalCompDAL.GetCompGroupListData(null, propertyID).Where(x => x.Active == true).ToList();
        }
        public List<CompGroup> GetActiveCompGroupListData(long TerminalGroupID, long PropertyID)
        {
            return TerminalCompDAL.GetActiveCompGroupListData(TerminalGroupID, PropertyID);
        }
        public List<TerminalGroup> GetTerminalCompGroupsByID(long terminalCompID, long propertyId, bool? isPropertyGroup = null)
        {
            return TerminalCompDAL.GetTerminalCompGroupsByID(terminalCompID, propertyId, isPropertyGroup);
        }
        public List<LookupInfo> GetActiveCompsByPropertyId(long propertyId)
        {
            return TerminalCompDAL.GetActiveCompsByPropertyId(propertyId);
        }
        #endregion

        #region Insert Comp Terminal Group and Terminal Comp Group
        public long InsertTerminalCompGroups(CompGroupXRef compGroup)
        {
            return TerminalCompDAL.InsertTerminalCompGroups(compGroup);
        }
        public long InsertCompTerminalGroups(CompTerminalGroupXRef terminalCompGroup)
        {
            return TerminalCompDAL.InsertCompTerminalGroups(terminalCompGroup);
        }
        #endregion        
    }
}
