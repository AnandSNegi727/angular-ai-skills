using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Utilities;

namespace BUSINESS.SyncPlayer
{
    public class ATIAddressScrubber
    {
        PennUnivDBDB _db = new PennUnivDBDB();
        private long _propertyId = -1;

        public UC_X_AddressType Mailing { get; private set; }
        public UC_X_AddressType Business { get; private set; }

        public ATIAddressScrubber(long propertyId)
        {
            _propertyId = propertyId;

            Mailing = GetMailingAddressType();
            Business = GetBusinessAddressType();
        }

        public List<UC_PL_Address> ValidateAddresses(List<UC_PL_Address> playerAddresses, long? transactionId = null)
        {
            long sourcePropertyId = GetPropertyIDFromAddressTypeID(playerAddresses[0].AddressTypeID.Value);

            // if source is ATI, ensure outbound records match the following
            // 
            if (PropertyUtils.IsATIProperty(sourcePropertyId))
                return playerAddresses;

            // this address list is sourced from a Bally property, so use the following rules to convert to an ATI source
            if (playerAddresses.Count == 1)
            {
                // if the address is a HOME address
                if (IsMailingAddress(playerAddresses[0])) // mailing is considered 'home' in ati
                {
                    // send two addresses to the ATI property, one as "mail" and one as "resi"
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
                else
                {
                    // send a single address to the ATI property as mail only
                    var cur = playerAddresses[0];
                    var newAddressList = new List<UC_PL_Address>();
                    newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });

                    // send updated address list
                    return newAddressList;
                }
            }
            else if (playerAddresses.Count == 2)
            {
                // if no primary address is set, log and make no changes
                if (!playerAddresses.Exists(a => a.Primary.Value))
                {
                    _db.usp_UC_L_LawsProcessLog_Insert(DateTime.Now, transactionId, playerAddresses[0].PlayerID, null, _propertyId, null, null, null, null, "Player has no primary address.");
                }
                else
                {
                    // get the first primary address
                    var primary = playerAddresses.First(a => a.Primary.Value);
                    var newAddressList = new List<UC_PL_Address>();
                    if (IsMailingAddress(primary))
                    {
                        // send two addresses to the ATI property, one as "mail" and one as "resi"
                        var cur = primary;
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = true, Returned = cur.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = cur.Address1, Address2 = cur.Address2, Address3 = cur.Address3, City = cur.City, CountryCodeID = cur.CountryCodeID, StateCodeID = cur.StateCodeID, ZipCode = cur.ZipCode, ZipPlusFour = cur.ZipPlusFour, Active = cur.Active, Primary = false, Returned = cur.Returned });
                    }
                    else // the primary address is a business address
                    {
                        var resi = playerAddresses.First(a => a.Primary.Value == false); // get the other address
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Business.AddressTypeID, Address1 = primary.Address1, Address2 = primary.Address2, Address3 = primary.Address3, City = primary.City, CountryCodeID = primary.CountryCodeID, StateCodeID = primary.StateCodeID, ZipCode = primary.ZipCode, ZipPlusFour = primary.ZipPlusFour, Active = primary.Active, Primary = true, Returned = primary.Returned });
                        newAddressList.Add(new UC_PL_Address { AddressTypeID = Mailing.AddressTypeID, Address1 = resi.Address1, Address2 = resi.Address2, Address3 = resi.Address3, City = resi.City, CountryCodeID = resi.CountryCodeID, StateCodeID = resi.StateCodeID, ZipCode = resi.ZipCode, ZipPlusFour = resi.ZipPlusFour, Active = resi.Active, Primary = false, Returned = resi.Returned });
                    }

                    return newAddressList;
                }
            }

            return playerAddresses;
        }

        private long GetPropertyIDFromAddressTypeID(long addressTypeID)
        {
            var addressType = _db.usp_UC_X_AddressType_GetFirst(AddressTypeID: addressTypeID);

            return addressType.PropertyID.Value;
        }

        private bool IsMailingAddress(UC_PL_Address address)
        {
            var type = _db.usp_UC_X_AddressType_GetFirst(AddressTypeID: address.AddressTypeID);
            return (type != null && type.AddressTypeMasterID == 1);
        }

        private UC_X_AddressType GetMailingAddressType()
        {
            var addressType = _db.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 1);

            return addressType;
        }

        private UC_X_AddressType GetBusinessAddressType()
        {
            var addressType = _db.usp_UC_X_AddressType_GetFirst(PropertyID: _propertyId, AddressTypeMasterID: 3);

            return addressType;
        }
    }
}
