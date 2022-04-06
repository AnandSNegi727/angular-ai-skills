using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Utilities;

namespace QuickMerge.Business.SyncPlayer
{
    public class BallyAddressScrubber
    {
        PennUnivDBDB db = new PennUnivDBDB();

        /// <summary>
        /// Validates the addresses.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="playerAddresses">The player addresses.</param>
        /// <param name="propertyId">The property identifier.</param>
        public void ValidateAddresses(long playerId, List<UC_PL_Address> playerAddresses, long propertyId)
        {
            if (playerAddresses != null && playerAddresses.Count > 0)
            {
                long sourcePropertyId = GetPropertyIDFromAddressTypeID(playerAddresses[0].AddressTypeID.Value);

                // if source is bally, exit.  sources match so no scrubbing is needed.
                if (PropertyUtils.IsBallyProperty(sourcePropertyId))
                    return;

                // if there are two addresses, check if they match
                if (playerAddresses.Count == 2)
                {
                    var address1 = playerAddresses[0];
                    var address2 = playerAddresses[1];

                    if (SafeDataUtil.SafeString(address1.Address1) == SafeDataUtil.SafeString(address2.Address1)
                            && SafeDataUtil.SafeString(address1.Address2) == SafeDataUtil.SafeString(address2.Address2)
                            && SafeDataUtil.SafeString(address1.Address3) == SafeDataUtil.SafeString(address2.Address3)
                            && SafeDataUtil.SafeString(address1.City) == SafeDataUtil.SafeString(address2.City)
                            && SafeDataUtil.SafeString(address1.StateCodeID) == SafeDataUtil.SafeString(address2.StateCodeID)
                            && SafeDataUtil.SafeString(address1.ZipCode) == SafeDataUtil.SafeString(address2.ZipCode))
                    {
                        // if the addresses match, combine them into the 'S2S_home' address
                        // get the 'Home' addressTypeId using '1' for MasterID, since this is home
                        var addressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                        playerAddresses.RemoveAt(1);
                        address1.AddressTypeID = addressType.AddressTypeID;
                    }
                }
                else if (playerAddresses.Count == 1)
                {
                    // if 1 address and resi (i.e. addressTypeMaster = 1), set to S2S_home
                    // if 1 address and mail (i.e. addressTypeMaster = 3), set to S2S_business

                    // get address type to send 
                    var homeAddrType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 1, PropertyID: propertyId);
                    var businessAddrType = db.usp_UC_X_AddressType_GetFirst(AddressTypeMasterID: 3, PropertyID: propertyId);

                    if (homeAddrType == null)
                        db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found with master=1 for this propertyId");
                    else if (businessAddrType == null)
                        db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found with master=3 for this propertyId");
                    else
                    {
                        var currentAddressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeID: playerAddresses[0].AddressTypeID);
                        if (currentAddressType == null)
                            db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "No address type found in player's address record");
                        else
                        {
                            if (currentAddressType.AddressTypeMasterID == 1)
                                playerAddresses[0].AddressTypeID = homeAddrType.AddressTypeID;
                            else if (currentAddressType.AddressTypeMasterID == 3)
                                playerAddresses[0].AddressTypeID = businessAddrType.AddressTypeID;
                            else
                                db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, null, playerId, null, propertyId, null, null, "false", null, "player's address record type has invalid master type id");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the property identifier from address type identifier.
        /// </summary>
        /// <param name="addressTypeID">The address type identifier.</param>
        /// <returns></returns>
        private long GetPropertyIDFromAddressTypeID(long addressTypeID)
        {
            var addressType = db.usp_UC_X_AddressType_GetFirst(AddressTypeID: addressTypeID);

            return addressType.PropertyID.Value;
        }
    }
}
