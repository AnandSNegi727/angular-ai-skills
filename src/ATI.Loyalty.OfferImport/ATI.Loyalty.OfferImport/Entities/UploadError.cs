using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class UploadError
    {
        public string Sheet { get; set; }
        public string Line { get; set; }
        public string ErrorMessage { get; set; }
    }
}
