using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IAgreementsDAL
    {
        AgreementOffers GetAgreementOffer(long tourID);
    }
}
