using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using HA.Mohegan.Data;
using HA.Mohegan.Common.Entity;

namespace HA.Mohegan.LoungeService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ILoungeService" in both code and config file together.
    [ServiceContract]
    public interface ILoungeService
    {
        [OperationContract]
        bool IsRegisteredClient();

        [OperationContract]
        ApplicationData GetApplicationData();

        [OperationContract]
        LoginResponse Login(string UserName, string Password, string Domain, long LocationID);

        [OperationContract]
        PlayerInfoResponse GetPlayerInfo(string PlayerID, long loungeID);

        [OperationContract]
        RedeemResponse RedeemLoungeEntry(RedeemRequest RedeemRequest);
    }
}
