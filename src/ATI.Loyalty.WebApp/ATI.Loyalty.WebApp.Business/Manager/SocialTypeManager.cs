using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using System.Data;

namespace BUSINESS.Manager
{
  public class SocialTypeManager
    {

      public List<SocialNetworkType> GetSocialTypeListData(string SocialTypeName, bool? Active)
      {
          return SocialTypeDAL.GetSocialTypeListData(SocialTypeName,Active);
      }

      public long InsertSocialType(SocialNetworkType socialType)
      {
          return SocialTypeDAL.InsertSocialType(socialType);
      }

      public long UpdateSocialType(SocialNetworkType socialType)
      {
          return SocialTypeDAL.UpdateOfferType(socialType);
      }
    }
}
