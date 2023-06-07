using ATI.EAPI.Entities.Verification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class ContactVerificationResponse
    {
        public VerificationResponse VerificationResponse { get; set; }
        public bool Sucess { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public ContactVerificationResponse()
        {
            VerificationResponse = new VerificationResponse();
        }
    }
}
