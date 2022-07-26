using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System.Data;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class PlayerArchivalStatusVM : ViewModelBase
    {
        
        public DataTable GetArchivalActivity(long playerId)
        {
            ClientManager manager = new ClientManager();
            DataTable dtPlayerArchival = manager.GetPlayerArchivalActivity(playerId);
            return dtPlayerArchival;
        }
        public DataTable GetArchivalLastActivity(long playerId, long defaultPropertyId)
        {
            ClientManager manager = new ClientManager();
            DataTable dtPlayerArchival = manager.GetArchivalLastActivity(playerId, defaultPropertyId);
            return dtPlayerArchival;
        }
        public DataSet InsertIntoPlayerArchivingDetailsMassUpload(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId)
        {
            ClientManager manager = new ClientManager();
            DataSet dsPlayerMassUploadIns = manager.InsertIntoPlayerArchivingDetailsMassUpload(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId);
            return dsPlayerMassUploadIns;
        }
        public bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null)
        {
            ClientManager manager = new ClientManager();
            bool updateStatus = manager.UpdatePlayerArchivingDetailsStopStatusCode(playerArchivalData, operationType, userId, source, authorizerId, stopCodeStatus, fromStopCodeStatus, isUniverse, archiveFlag, propertyId,propertiesGamingDates);
            return updateStatus;
        }
        public UserLoginDataStore GetLoginDetails(string domain, string userName)
        {
            ClientManager manager = new ClientManager();
            UserLoginDataStore loginResult = manager.GetLoginDetails(domain, userName);
            return loginResult;
        }
        public bool UpdateNotArchivePlayer(PlayerUnArchive unArchive)
        {
            ClientManager manager = new ClientManager();
            bool updateStatus = manager.UpdateNotArchivePlayer(unArchive);
            return updateStatus;
        }
    }
}
