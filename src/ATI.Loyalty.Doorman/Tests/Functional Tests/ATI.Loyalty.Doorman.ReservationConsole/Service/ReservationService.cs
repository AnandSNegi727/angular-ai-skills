using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using System.Xml.Serialization;
using System.IO;
using System.Xml;

namespace ReservationConsole.Service
{
    public class ReservationService : SeamlessShopAndBook
    {
        public UpsellRequestResponse UpsellRequest(UpsellRequest request)
        {
            // modify response to suit debugging needs
            return new UpsellRequestResponse { HTNG_HotelRoomTypeUpsellRS = new HTNG_HotelRoomTypeUpsellRS() };
        }

        public RetrieveReservationsResponse RetrieveReservations(RetrieveReservations request)
        {
             RetrieveReservationsResponse objresponse = new RetrieveReservationsResponse();
            try
            {
                // modify response to suit debugging needs
                string AccountNo = string.Empty;
                string PropertyID = string.Empty;
                string IncludeChoiceCredits = "false";
                XmlElement[] TPA_Extensions = request.OTA_ReadRQ.ReadRequests.HotelReadRequest[0].TPA_Extensions.Any;
                foreach (XmlElement _Element in TPA_Extensions)
                {
                    switch (_Element.Name)
                    {
                        case "AccountNumber":
                            AccountNo = _Element.InnerText;
                            break;
                        case "PropertyID":
                            PropertyID = _Element.InnerText;
                            break;
                        case "IncludeChoiceCredits":
                            IncludeChoiceCredits = _Element.InnerText;
                            break;
                    }
                }
                // return new RetrieveReservationsResponse { OTA_ResRetrieveRS = new OTA_ResRetrieveRS() };
                Console.WriteLine("UniqueID : " + request.OTA_ReadRQ.UniqueID.ID);
                Console.WriteLine("RequestorID : " + request.OTA_ReadRQ.POS[0].RequestorID.ID);
 Console.WriteLine("RequestorID Type: " + request.OTA_ReadRQ.POS[0].RequestorID.Type);
                Console.WriteLine("Account # : " + AccountNo);
                Console.WriteLine("PropertyID : " + PropertyID);
                Console.WriteLine("IncludeChoiceCredits : " + IncludeChoiceCredits);

                objresponse.OTA_ResRetrieveRS = new OTA_ResRetrieveRS();

                XmlDocument doc = new XmlDocument();
                List<XmlElement> AnyXmlElement = new List<XmlElement>();
                List<XmlElement> AnyXmlElement1 = new List<XmlElement>();

                //stepA
                XmlElement _XmlElement = doc.CreateElement("CurrentChoiceCredit");
                _XmlElement.InnerText = "76";
                AnyXmlElement.Add(_XmlElement);
                TPA_ExtensionsType objtpa = new TPA_ExtensionsType();
                objtpa.Any = AnyXmlElement.ToArray<XmlElement>();



                RateTypeRate[] objrattyperate = new RateTypeRate[1];
                objrattyperate[0] = new RateTypeRate();
                objrattyperate[0].TPA_Extensions = objtpa;



                //stepB
                XmlElement _XmlElement1 = doc.CreateElement("CurrentChoiceCredit");
                _XmlElement1.InnerText = "74";
                AnyXmlElement1.Add(_XmlElement1);
                TPA_ExtensionsType objtpa1 = new TPA_ExtensionsType();
                objtpa1.Any = AnyXmlElement1.ToArray<XmlElement>();

                RateTypeRate[] objrattyperate1 = new RateTypeRate[1];
                objrattyperate1[0] = new RateTypeRate();
                objrattyperate1[0].TPA_Extensions = objtpa1;



                RoomStayTypeRoomRatesRoomRate[] objr = new RoomStayTypeRoomRatesRoomRate[2];

                objr[0] = new RoomStayTypeRoomRatesRoomRate();
                objr[0].Rates = objrattyperate;
                objr[1] = new RoomStayTypeRoomRatesRoomRate();              
                objr[1].Rates = objrattyperate1;

                //=====
                RoomStayTypeRoomRates objroomrates = new RoomStayTypeRoomRates();
                objroomrates.RoomRate = objr;
                //=====

                RoomStaysTypeRoomStay[] objRes = new RoomStaysTypeRoomStay[1];
                objRes[0] = new RoomStaysTypeRoomStay();
                objRes[0].RoomRates = objroomrates;

                //======
                HotelReservationType[] objHotelType = new HotelReservationType[1];
                objHotelType[0] = new HotelReservationType();
                objHotelType[0].RoomStays = objRes;

                //======


                OTA_ResRetrieveRSReservationsList objRlist = new OTA_ResRetrieveRSReservationsList();
                objRlist.HotelReservation = objHotelType;

                //=======
                OTA_ResRetrieveRS objresult = new OTA_ResRetrieveRS();
                objresult.ReservationsList = objRlist;

                //=======
                objresponse.OTA_ResRetrieveRS = objresult;

            }
            catch (Exception)
            {


            }
            return objresponse;

        }

        public ProcessReservationRequestResponse ProcessReservationRequest(ProcessReservationRequest request)
        {
            // modify response to suit debugging needs
            return new ProcessReservationRequestResponse { OTA_HotelResRS = new HotelResResponseType() };
        }

        public CheckAvailabilityResponse CheckAvailability(CheckAvailability request)
        {
            // modify response to suit debugging needs
            return new CheckAvailabilityResponse { OTA_HotelAvailRS = new OTA_HotelAvailRS() };
        }
        public static T DeserializeXmlStringToObject<T>(string xmlString)
        {
            XmlSerializer xmls = new XmlSerializer(typeof(T));

            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(xmlString)))
            {
                return (T)xmls.Deserialize(ms);
            }
        }




       
    }

}
