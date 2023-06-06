using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Business.Interfaces
{
    public interface IContactVerificationStatusDAL
    {
        List<ContactVerificationStatus> GetAllContactVerificationStatus();
    }
}
