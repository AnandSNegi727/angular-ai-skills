using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.Utilities
{
    public static class ContactInformationHelper
    {
        public static void ValidateAndUpdatePreferredContactInfo<T>(long playerTypeID, string inputType, IList<T> savedContactInfoColleciton, ClientManager clientmanager)
        {
            var isPreferred = false;
            if (inputType.Equals(GlobalConstants.ADDRESS, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)savedContactInfoColleciton;
                if (lstPlayerAddressCI == null)
                {
                    return;
                }
                isPreferred = lstPlayerAddressCI != null && lstPlayerAddressCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerAddressCI.Where(x => x.ID != playerTypeID && !x.BadAddress)?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    clientmanager.UpdateAddress(newPreferredInfo);
                }
            }
            else if (inputType.Equals(GlobalConstants.EMAIL, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerEmail> lstPlayerEmailCI = (List<PlayerEmail>)savedContactInfoColleciton;
                if (lstPlayerEmailCI == null)
                {
                    return;
                }
                isPreferred = lstPlayerEmailCI != null && lstPlayerEmailCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerEmailCI.Where(x => x.ID != playerTypeID && !x.BadEmail && !x.ContactStatusTypeID.IsIn(ClientManager.GetContactStatusId(ContactStatusTypeEnum.RefusedNoneProvided), ClientManager.GetContactStatusId(ContactStatusTypeEnum.Bad)))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.TransactionDate = DateTime.Now;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    clientmanager.UpdateEmail(newPreferredInfo);
                }
            }
            else if (inputType.Equals(GlobalConstants.PHONE, StringComparison.InvariantCultureIgnoreCase))
            {
                List<PlayerPhone> lstPlayerPhoneCI = (List<PlayerPhone>)savedContactInfoColleciton;
                if (lstPlayerPhoneCI == null)
                {
                    return;
                }
                isPreferred = lstPlayerPhoneCI != null && lstPlayerPhoneCI.Any(x => x.ID == playerTypeID && x.Active == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerPhoneCI.Where(x => x.ID != playerTypeID && !x.BadPhone && !x.ContactStatusTypeID.IsIn(ClientManager.GetContactStatusId(ContactStatusTypeEnum.RefusedNoneProvided), ClientManager.GetContactStatusId(ContactStatusTypeEnum.Bad)))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.TransactionDate = DateTime.Now;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    clientmanager.UpdatePlayerPhone(newPreferredInfo);
                }
            }
            else if (inputType.Equals(GlobalConstants.SOCIAL, StringComparison.InvariantCultureIgnoreCase))
            {
                List<ContactSocial> lstPlayerSocialCI = (List<ContactSocial>)savedContactInfoColleciton;
                if (lstPlayerSocialCI == null)
                {
                    return;
                }
                isPreferred = lstPlayerSocialCI != null && lstPlayerSocialCI.Any(x => x.PlayerSocialID == playerTypeID && x.Status == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerSocialCI.Where(x => x.PlayerSocialID != playerTypeID && !x.BadSocial && !x.ContactStatusTypeID.IsIn(ClientManager.GetContactStatusId(ContactStatusTypeEnum.RefusedNoneProvided), ClientManager.GetContactStatusId(ContactStatusTypeEnum.Bad)))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    clientmanager.UpdateContactInfoSocial(newPreferredInfo);
                }
            }
            else if (inputType.Equals(GlobalConstants.SMS, StringComparison.InvariantCultureIgnoreCase))
            {
                List<ContactSMS> lstPlayerSMSCI = (List<ContactSMS>)savedContactInfoColleciton;
                if (lstPlayerSMSCI == null)
                {
                    return;
                }
                isPreferred = lstPlayerSMSCI != null && lstPlayerSMSCI.Any(x => x.PlayerSMSID == playerTypeID && x.Status == true && x.Preferred == true);

                if (!isPreferred)
                {
                    return;
                }
                var newPreferredInfo = lstPlayerSMSCI.Where(x => x.PlayerSMSID != playerTypeID && !x.BadSMS && !x.ContactStatusTypeID.IsIn(ClientManager.GetContactStatusId(ContactStatusTypeEnum.RefusedNoneProvided), ClientManager.GetContactStatusId(ContactStatusTypeEnum.Bad)))?.OrderByDescending(x => x.UpdatedDate)?.FirstOrDefault();
                if (newPreferredInfo != null)
                {
                    newPreferredInfo.Preferred = true;
                    newPreferredInfo.UpdatedDate = DateTime.Now;
                    clientmanager.UpdateContactInfoSMS(newPreferredInfo);
                }
            }

        }
    }
}
