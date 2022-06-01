using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class IdentificationTypeEnrollRequirement
    {
        public long IdentificationTypeId { get; set; }

        public bool HasExpirationDate { get; set; }

        public bool HasCountry { get; set; }

        public bool HasState { get; set; }

        public bool HasNationality { get; set; }

        public bool HasGender { get; set; }

        public bool HasVerifyDate { get; set; }
    }
}
