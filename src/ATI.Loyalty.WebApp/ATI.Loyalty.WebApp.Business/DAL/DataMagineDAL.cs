using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.External.DataMagine.DataMagine;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    public class DataMagineDAL
    {
        public enum DMDocType {webcam, document}

        private static ConfigDetailValues cfg = ConfigDetailsDAL.GetConfigDetailsByCode("DataMagine");

        public static byte[] GetLastImage(string patronid, DMDocType doctype, int width)
        {
            try
            {
                DMServiceSoapClient client = new DMServiceSoapClient("DMServiceSoap", cfg.ConfigValue2);
                DoSearchCriteria req = new DoSearchCriteria()
                {
                    UserID = cfg.ConfigValue3,
                    Password = cfg.ConfigValue4,
                    PSWEncryptionTag = -1,
                    SegmentNo = -1,
                    SoFarSegment = 0,
                    ViewName = "PATRON_FILES",
                    IndexArray = new Index[]
                {
                    new Index() {IndexName = "PATRON#", IndexValue = patronid, EncryptionTag = 0},
                    new Index() {IndexName = "DOCUMENT_TYPE", IndexValue = doctype==DMDocType.webcam?cfg.ConfigValue5:cfg.ConfigValue6, EncryptionTag = 0}
                },
                    OneOnly = false
                };
                var res = client.DoSearch(req);
                if (res != null)
                {
                    if (res.DocumentList.Count() > 0)
                    {
                        var last = res.DocumentList.Last();
                        GetConvertedDocumentDataCriteria req1 = new GetConvertedDocumentDataCriteria()
                        {
                            UserID = cfg.ConfigValue3,
                            Password = cfg.ConfigValue4,
                            PSWEncryptionTag = -1,
                            DocumentInfo = last,
                            ImageConvert = new ImageConvertStr() { Format = "png", Width = width, Crop = 0 }
                        };
                        var res1 = client.GetConvertedDocumentData(req1);
                        if (res1 != null)
                        {
                            if (res1.DocumentDataList.Count() > 0)
                                return res1.DocumentDataList[0].DocumentData;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLastImage", "DataMagineDAL", ex.Message);
            }
            return null;
        }
    }
}
