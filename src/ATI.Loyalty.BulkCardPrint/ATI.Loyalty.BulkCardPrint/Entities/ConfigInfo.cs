using System;

namespace BulkCardPrintCardPrint.Entities
{
    public class ConfigInfo
    {
        public long ConfigId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string SpyderURL { get; set; }
        public DateTime? DOB { get; set; }
        public int MaxCards { get; set; }
        public int DefaultNumberToPrint { get; set; }

        public string EncryptionKey { get; set; }

        public long FirstNameConfigDetailId { get; set; }
        public long LastNameConfigDetailId { get; set; }
        public long AddressConfigDetailId { get; set; }
        public long CityConfigDetailId { get; set; }
        public long StateConfigDetailId { get; set; }
        public long ZipCodeConfigDetailId { get; set; }
        public long SpyderURLConfigDetailId { get; set; }
        public long DOBConfigDetailId { get; set; }
        public long MaxCardsConfigDetailId { get; set; }
        public long DefaultNumberToPrintConfigDetailId { get; set; }
    }
}
