using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ReservationConsole;
using System.Xml;

namespace ConsoleClientTester
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Console client tester");
            Console.WriteLine();

            //SeamlessShopAndBookClient client = new SeamlessShopAndBookClient();


            try
            {

                SeamlessShopAndBookClient objSeamlessShopAndBookClient = new SeamlessShopAndBookClient("SeamlessShopAndBookPort");
                //==========================================================================================

                OTA_ReadRQ Objrequest = new OTA_ReadRQ();

                Objrequest.UniqueID = new UniqueID_Type();

                ///Objrequest.UniqueID.ID = objres.UniqueID;
                Objrequest.UniqueID.ID = "12345678";

                Objrequest.POS = new SourceType[1];
                Objrequest.POS[0] = new SourceType();
                Objrequest.POS[0].RequestorID = new SourceTypeRequestorID();
                Objrequest.POS[0].RequestorID.ID = "0987654321";
                Objrequest.POS[0].RequestorID.Type = "14";


                XmlDocument doc = new XmlDocument();
                List<XmlElement> AnyXmlElement = new List<XmlElement>();
                XmlElement _XmlElement = doc.CreateElement("AccountNumber");
                _XmlElement.InnerText = "3001525";
                AnyXmlElement.Add(_XmlElement);

                XmlElement _XmlElement1 = doc.CreateElement("PropertyID");
                _XmlElement1.InnerText = "G1";
                AnyXmlElement.Add(_XmlElement1);

                XmlElement _XmlElement2 = doc.CreateElement("IncludeChoiceCredits");
                _XmlElement2.InnerText = "true";
                AnyXmlElement.Add(_XmlElement2);


                Objrequest.ReadRequests = new OTA_ReadRQReadRequests();

                Objrequest.ReadRequests.HotelReadRequest = new OTA_ReadRQReadRequestsHotelReadRequest[1];
                Objrequest.ReadRequests.HotelReadRequest[0] = new OTA_ReadRQReadRequestsHotelReadRequest();

                Objrequest.ReadRequests.HotelReadRequest[0].TPA_Extensions = new TPA_ExtensionsType();

                Objrequest.ReadRequests.HotelReadRequest[0].TPA_Extensions.Any = AnyXmlElement.ToArray<XmlElement>();

                //OTA_ResRetrieveRS objresult = new OTA_ResRetrieveRS();
                var objresult = objSeamlessShopAndBookClient.RetrieveReservations(new RetrieveReservations { OTA_ReadRQ = Objrequest });
                
                if (objresult != null)
                {
                    Console.WriteLine("Response received");
                    OTA_ResRetrieveRSReservationsList objRlist = new OTA_ResRetrieveRSReservationsList();
                    objRlist = objresult.OTA_ResRetrieveRS.ReservationsList;


                    if (objRlist != null)
                    {
                        HotelReservationType[] objType = new HotelReservationType[0];
                        objType = objRlist.HotelReservation;

                        if (objType != null)
                        {
                            RoomStaysTypeRoomStay[] objRes = new RoomStaysTypeRoomStay[0];

                            objRes = objType[0].RoomStays;

                            if (objRes != null)
                            {
                                RoomStayTypeRoomRates objroomrates = new RoomStayTypeRoomRates();
                                objroomrates = objRes[0].RoomRates;

                                double cred = 0;
                                if (objroomrates != null)
                                {
                                    RoomStayTypeRoomRatesRoomRate[] objrates = objroomrates.RoomRate;
                                    //  int RoomRatCount = 0;
                                    foreach (RoomStayTypeRoomRatesRoomRate varitem in objrates)
                                    {

                                        RateTypeRate[] objrattyperate = varitem.Rates;

                                        if (objrattyperate.Length > 0)
                                        {
                                            TPA_ExtensionsType objext = objrattyperate[0].TPA_Extensions;
                                        }

                                        if (objrattyperate.Length > 0)
                                        {
                                            XmlElement[] tpa = objrattyperate[0].TPA_Extensions.Any;


                                            string choicecredit;

                                            foreach (XmlElement item in tpa)
                                            {
                                                switch (item.Name)
                                                {
                                                    case "CurrentChoiceCredit":
                                                        choicecredit = item.InnerText ;
                                                        if (choicecredit != null)
                                                        {
                                                            cred = cred + Convert.ToDouble(choicecredit);
                                                        }

                                                        break;
                                                    default:
                                                        break;
                                                }

                                            }
                                        }
                                        
                                    }
                                                                    



                                }
                                Console.WriteLine("room rates found" + cred.ToString() );

                                //if (objroomrates != null)
                                //{
                                //    Console.WriteLine("room rates found");
                                //}
                            }






                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception thrown: " + ex.Message);

                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                    Console.WriteLine("inner: " + ex.Message);
                }
            }

            Console.ReadLine();
        }
    }

}
