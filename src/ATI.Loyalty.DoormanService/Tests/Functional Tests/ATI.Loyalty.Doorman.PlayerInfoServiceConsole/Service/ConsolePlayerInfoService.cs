using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace PlayerInfoServiceConsole.Service
{
    public class ConsolePlayerInfoService : PlayerInfo
    {
        public validatePlayerPinResponse validatePlayerPin(validatePlayerPin request)
        {
            Console.WriteLine("Validating Pin");

            return new validatePlayerPinResponse { validatePlayerAck = new c_validatePlayerAck { playerId = "12345" } };
        }

        public getBasicPlayerInfoResponse getBasicPlayerInfo(getBasicPlayerInfo request)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("getBasicPlayerInfo called"));
            Console.ResetColor();

            var infoList        = new List<c_playerInfoList>();
            var anyXmlElement   = new List<XmlElement>();

            // Setup the xml doc and namespace
            XmlDocument doc         = new XmlDocument();
            XNamespace  ns          = "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli";
            XmlElement  compElement = doc.CreateElement("ns11", "playerBalance", ns.ToString());

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("Created comp element"));
            Console.ResetColor();

            XmlAttribute accountAvailability = doc.CreateAttribute("ns11", "accountAvailability", ns.ToString());
            accountAvailability.Value = "34721000";

            XmlAttribute accountBalance = doc.CreateAttribute("ns11", "accountBalance", ns.ToString());
            accountBalance.Value = "34722000";
            
            XmlAttribute compItemId = doc.CreateAttribute("ns11", "compItemId", ns.ToString());
            compItemId.Value = "123";
            
            XmlAttribute compLocId = doc.CreateAttribute("ns11", "compLocId", ns.ToString());
            compLocId.Value = "123";
            
            XmlAttribute accountId = doc.CreateAttribute("ns11", "accountId", ns.ToString());
            accountId.Value = "1234567";

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("accountAvailability: '{0}', accountBalance: '{1}', compItemId: '{2}', compLocId: '{3}', accountId: '{4}'",
                                            accountAvailability.Value, accountBalance.Value, compItemId.Value, compLocId.Value, accountId.Value));
            Console.ResetColor();

            compElement.Attributes.Append(accountAvailability);
            compElement.Attributes.Append(accountBalance);
            compElement.Attributes.Append(compItemId);
            compElement.Attributes.Append(compLocId);
            compElement.Attributes.Append(accountId);

            anyXmlElement.Add(compElement);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("Added attributes to comp element"));
            Console.ResetColor();


            // Set up the player info
            c_playerInfoList playerList = new c_playerInfoList();
            playerList.playerProfile = new playerProfile[1];
            playerList.playerProfile[0].firstName = "Julian";
            playerList.playerProfile[0].lastName1 = "Casablancas";
            playerList.playerProfile[0].birthDate = Convert.ToDateTime("08/23/1978");
            playerList.playerProfile[0].anniversaryDate = Convert.ToDateTime("08/23/1988");
            playerList.playerProfile[0].playerProperty = "G1";
            playerList.playerProfile[0].playerRank = "4";
            playerList.playerProfile[0].rankName = "Black";
            playerList.playerProfile[0].birthDateSpecified = true;
            playerList.playerProfile[0].Any = anyXmlElement.ToArray();
            playerList.playerId = "1235891";

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("Created player profile; name: '{0} {1}', birthday: '{2}', anniversary: '{3}', playerProperty: '{4}', playerRank: '{5}', rankName: '{6}', birthdate specified: '{7}', any: '{8}', playerId: '{9}'",
                                            playerList.playerProfile[0].firstName, playerList.playerProfile[0].lastName1, playerList.playerProfile[0].birthDate, playerList.playerProfile[0].anniversaryDate, playerList.playerProfile[0].playerProperty,
                                            playerList.playerProfile[0].playerRank, playerList.playerProfile[0].rankName, playerList.playerProfile[0].birthDateSpecified.ToString(), playerList.playerProfile[0].Any.ToString(), playerList.playerId));
            Console.ResetColor();

            infoList.Add(playerList);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("Added playerList to infoList"));
            Console.ResetColor();

            var resp = new getBasicPlayerInfoResponse();
            resp.playerInfoList = infoList.ToArray();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(String.Format("Converted infoList to array and added to resp.playerInfoList"));
            Console.ResetColor();

            return resp;
        }

        public c_playerInfoAction modifyPlayerInfo(c_modifyPlayerInfo info)
        {
            Console.WriteLine("MODIFY PLAYER INFO is called.");
            c_playerInfoAction resp = null;

            ///////////////////////////
            // Property ID
            XmlDocument doc = new XmlDocument();
            List<XmlAttribute> attrList = info.AnyAttr.ToList<XmlAttribute>();

            Boolean receivedPropertyId = false;
            foreach (XmlAttribute attr in attrList)
            {
                if (attr.Name == "a:propertyId")
                {
                    String propertyId = attr.Value;
                    if (String.IsNullOrEmpty(propertyId))
                        throw new Exception("modifyPlayerInfo received a null or empty propertyId.");
                    else if (propertyId != "G1")
                        throw new Exception(String.Format("modifyPlayerInfo received invalid propertyId: '{0}'", propertyId));

                    receivedPropertyId = true;
                }
            }
            if (!receivedPropertyId)
                throw new Exception("modifyPlayerInfo did not receive a propertyId value.");

            ///////////////////////////
            // Player ID
            long playerId = 0;
            if (!long.TryParse(info.playerId, out playerId))
                throw new Exception(String.Format("modifyPlayerInfo received an invalid PlayerId: '{0}' with non-numerical digits. Expecting the 9 numerical digit account number.", info.playerId));

            ///////////////////////////
            // Player Profile
            //if (info.playerProfile == null || (info.playerProfile != null && info.playerProfile.Length > 0))
            //    throw new Exception("modifyPlayerInfo recieved a null or empty playerProfile.");
            if (info.playerProfile != null && info.playerProfile.Length > 0)
            {
                foreach (var profile in info.playerProfile)
                {
                    Console.WriteLine("profile------------");
                    Console.WriteLine("profile.firstName : {0}", profile.firstName);
                    Console.WriteLine("profile.fullName : {0}", profile.fullName);
                    Console.WriteLine("profile.lastName1 : {0}", profile.lastName1);
                    Console.WriteLine("profile.lastName2 : {0}", profile.lastName2);
                    Console.WriteLine("profile.genderType : {0}", profile.genderType);
                }
            }


            ///////////////////////////
            // Player Address
            if (info.playerAddress != null && info.playerAddress.Length == 0)
                throw new Exception("modifyPlayerInfo received a null or empty playerAddress.");

            long postCode = 0;
            foreach (var address in info.playerAddress)
            {
                if (String.IsNullOrEmpty(address.addressType))
                    throw new Exception("modifyPlayerInfo received a null or empty addressType");
                else if (address.addressType != "S2S_home" && address.addressType != "S2S_business")
                    throw new Exception(String.Format("modifyPlayerInfo received an invalid addressType: '{0}'. Expects type \"S2S_home\" or \"S2S_business\".", address.addressType));
                else if (String.IsNullOrEmpty(address.addressLine1))
                    throw new Exception("modifyPlayerInfo received a null or empty addressLine1");
                else if (String.IsNullOrEmpty(address.stateProvCode))
                    throw new Exception("modifyPlayerInfo received a null or empty stateProvCode");
                else if (String.IsNullOrEmpty(address.addressCity))
                    throw new Exception("modifyPlayerInfo received a null or empty city");
                else if (String.IsNullOrEmpty(address.postCode))
                    throw new Exception("modifyPlayerInfo received a null or empty postCode");
                else if (!long.TryParse(address.postCode, out postCode))
                    throw new Exception(String.Format("modifyPlayerInfo received an invalid postCode: '{0}'. Expected 5 digit numerical postal code.", address.postCode));
                else if (address.postCode.Length != 5)
                    throw new Exception(String.Format("modifyPlayerInfo received an invalid postCode: '{0}'. Expected 5 digit numerical postal code. Received '{1}' digits.", address.postCode, address.postCode.Length));

                Console.WriteLine("playerAddress------------");
                Console.WriteLine("playerAddress.addressType : {0}", address.addressType);
                Console.WriteLine("playerAddress.addressLine1 : {0}", address.addressLine1);
                Console.WriteLine("playerAddress.addressLine2 : {0}", address.addressLine2);
                Console.WriteLine("playerAddress.addressLine3 : {0}", address.addressLine3);
                Console.WriteLine("playerAddress.addressLine4 : {0}", address.addressLine4);
                Console.WriteLine("playerAddress.addressCity : {0}", address.addressCity);
                Console.WriteLine("playerAddress.addressState : {0}", address.addressState);
                Console.WriteLine("playerAddress.stateProvCode : {0}", address.stateProvCode);
                Console.WriteLine("playerAddress.postCode : {0}", address.postCode);
            }


            ///////////////////////////
            // Player Email
            if (info.playerEmail == null || info.playerEmail.Length == 0)
                throw new Exception("modifyPlayerInfo received a null or empty playerEmail");

            if (info.playerEmail.Length > 0)
            {
                foreach (var email in info.playerEmail)
                {
                    if (String.IsNullOrEmpty(email.emailAddress))
                        throw new Exception("modifyPlayerInfo received a null or empty email address.");
                    else if(email.emailAddress.Length < 5)
                        throw new Exception(String.Format("modifyPlayerInfo received an email address with a length less than 5: '{0}'. Expected at least ?@?.?", email.emailAddress));

                    Console.WriteLine("email------------");
                    Console.WriteLine("email.emailAddress : {0}", email.emailAddress);
                }
            }


            ///////////////////////////
            // Player Phone
            if (info.playerPhone != null && info.playerPhone.Length == 0)
                throw new Exception("modifyPlayerInfo received a null or empty playerPhone.");

            foreach (var phone in info.playerPhone)
            {
                long phoneNumber = 0;
                // Phone Type
                if (String.IsNullOrEmpty(phone.phoneType))
                    throw new Exception("modifyPlayerInfo received a null or empty phoneType");
                else if (phone.phoneType != "S2S_home" && phone.phoneType != "S2S_cell")
                    throw new Exception(String.Format("modifyPlayerInfo received an invalid phoneType: '{0}'. Expects \"S2S_home\" or \"S2S_cell\".", phone.phoneType));

                // Phone Number
                if (String.IsNullOrEmpty(phone.phoneNumber))
                    throw new Exception("modifyPlayerInfo received a null or empty phoneNumber");
                else if (phone.phoneNumber != "0" && (phone.phoneNumber.Length != 10 || !long.TryParse(phone.phoneNumber, out phoneNumber)))
                    throw new Exception(String.Format("modifyPlayerInfo received an invalid phoneNumber: '{0}'. Expects a 10 numerical digit phone number.", phone.phoneNumber));

                Console.WriteLine("playerPhone------------");
                Console.WriteLine("playerPhone.phoneNumber : {0}", phone.phoneNumber);
                Console.WriteLine("playerPhone.phoneAreaCode : {0}", phone.phoneAreaCode);
                Console.WriteLine("playerPhone.phoneType : {0}", phone.phoneType);
            }


            // Generate response
            resp = new c_playerInfoAction();

            resp.playerId = info.playerId;
            resp.transAction = "updated";

            return resp;
        }

        public void updatePlayerComments(ref c_playerInfoList playerInfoList)
        {

        }

        public c_playerInfoList getPlayerInfo(c_getPlayerInfo getPlayerInfo1)
        {
            String propertyId = String.Empty;
            String accountId = String.Empty;
            String playerId = String.Empty;
            Boolean includeBalance = false;

            var tierList = new List<TierInfo>();
            tierList.Add(new TierInfo { TierID = "1", TierName = "Core" });
            tierList.Add(new TierInfo { TierID = "2", TierName = "Leap" });
            tierList.Add(new TierInfo { TierID = "3", TierName = "Ascend" });
            tierList.Add(new TierInfo { TierID = "4", TierName = "Soar" });
            tierList.Add(new TierInfo { TierID = "7", TierName = "Triumph" });

            // pick a random tier to return
            var rand = new Random();
            var tier = tierList[rand.Next(5)];

            Console.WriteLine("getPlayerInfo");
            Console.WriteLine("Account # :" + getPlayerInfo1.playerId);
            Console.WriteLine("TierID # :" + tier.TierID +"; Name " + tier.TierName);

            accountId = getPlayerInfo1.playerId;

            // Get the propertyId and includeBalances flag
            XmlAttribute[] xmlAttr=  getPlayerInfo1.AnyAttr;
            foreach (XmlAttribute attr in xmlAttr)
            {
                if (attr.Name.Contains("propertyId"))
                {
                    Console.WriteLine("Property Id # :" + attr.InnerText);
                    propertyId = attr.InnerText;
                }
                else if (attr.Name.Contains("includeBalances"))
                {
                    Console.WriteLine("Include Balances:" + attr.InnerText);
                    if (!Boolean.TryParse(attr.InnerText, out includeBalance))
                    {
                        Console.WriteLine(String.Format("Unable to parse includeBalances: '{0}'", attr.InnerText));
                        includeBalance = false;
                    }
                }
            }
            // Console.WriteLine("xmlAttr[0].Name" + xmlAttr[0].Name);
            /*
            if (xmlAttr[0].Name.Contains("propertyId"))
            {
                Console.WriteLine("Property Id # :" + xmlAttr[0].InnerText);
                propertyId = xmlAttr[0].InnerText;
            }
            else if (xmlAttr[1].Name == "propertyId")
            {
                Console.WriteLine("Property Id # :" + xmlAttr[1].InnerText);
                propertyId = xmlAttr[1].InnerText;
            }
            */
            c_playerInfoList objReturn = new c_playerInfoList();

            if (String.IsNullOrEmpty(propertyId))
                propertyId = "G1";

            if (accountId.Length == 7)
                playerId = propertyId + "00" + accountId;
            else if(accountId.Length == 9)
                playerId = propertyId + accountId;

            Console.WriteLine("accountId: " + accountId);
            Console.WriteLine("playerId:  " + playerId);

            var pId = GetPlayerID(playerId);
            DBNullChecker checker = new DBNullChecker();

            decimal pointsToNextTier = 12345;

            var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["HostDB"].ConnectionString);
            conn.Open();

            var cmd = new SqlCommand("dbo.usp_UC_PL_TierProgress_get", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("playerId", pId);
            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                objReturn.playerProfile = new playerProfile[1];
                objReturn.playerProfile[0] = new playerProfile();
                objReturn.playerProfile[0].firstName = checker.GetString(reader, 3);
                objReturn.playerProfile[0].lastName1 = checker.GetString(reader, 5);
                objReturn.playerProfile[0].birthDate = Convert.ToDateTime("01/01/1978");
                objReturn.playerProfile[0].anniversaryDate = Convert.ToDateTime("01/01/1988");
                objReturn.playerProfile[0].playerProperty = propertyId;
                objReturn.playerProfile[0].playerRank = checker.GetLong(reader, 11,0).ToString();
                objReturn.playerProfile[0].rankName = checker.GetString(reader, 12);
                objReturn.playerProfile[0].birthDateSpecified = true;
                objReturn.playerId = getPlayerInfo1.playerId;

                pointsToNextTier = checker.GetDecimal(reader, 20, 0);

                conn.Close();
            }
            else
            {
                objReturn.playerProfile = new playerProfile[1];
                objReturn.playerProfile[0] = new playerProfile();
                objReturn.playerProfile[0].firstName = "House";
                objReturn.playerProfile[0].lastName1 = "Advantage";
                objReturn.playerProfile[0].birthDate = Convert.ToDateTime("01/01/1978");
                objReturn.playerProfile[0].anniversaryDate = Convert.ToDateTime("01/01/1988");
                objReturn.playerProfile[0].playerProperty = "G1";
                objReturn.playerProfile[0].playerRank = tier.TierID;
                objReturn.playerProfile[0].rankName = tier.TierName;
                objReturn.playerProfile[0].birthDateSpecified = true;
                objReturn.playerId = getPlayerInfo1.playerId;
            }

            if (getPlayerInfo1.includeStops)
            {
                if (getPlayerInfo1.playerId.Contains("5591760"))
                {
                    objReturn.playerStop = new playerStop[1];
                    objReturn.playerStop[0] = new playerStop();
                    objReturn.playerStop[0].stopAction = "S2S_error";
                    objReturn.playerStop[0].stopType = "S2S_excluded";
                    objReturn.playerStop[0].stopActive = true;
                }
                else if (getPlayerInfo1.playerId.Contains("3000002"))
                {
                    objReturn.playerStop = new playerStop[1];
                    objReturn.playerStop[0] = new playerStop();
                    //objReturn.playerStop[0].stopAction = "S2S_error";
                    objReturn.playerStop[0].stopType = "S2S_suspendedCredit";
                    objReturn.playerStop[0].stopActive = true;
                }
                else if (getPlayerInfo1.playerId.Contains("3000003"))
                {
                    objReturn.playerStop = new playerStop[2];
                    objReturn.playerStop[0] = new playerStop();
                    objReturn.playerStop[0].stopAction = "S2S_error";
                    objReturn.playerStop[0].stopType = "S2S_excluded";
                    objReturn.playerStop[0].stopActive = false;
                    objReturn.playerStop[1] = new playerStop();
                    //objReturn.playerStop[0].stopAction = "S2S_error";
                    objReturn.playerStop[1].stopType = "S2S_suspendedCredit";
                    objReturn.playerStop[1].stopActive = true;
                }
            }

            if (getPlayerInfo1.includeEmails)
            {
                objReturn.playerEmail = new playerEmail[1];
                objReturn.playerEmail[0] = new playerEmail();
                objReturn.playerEmail[0].emailAddress = "xxx@xx.com";
            }

            if (getPlayerInfo1.includeAddresses)
            {
                objReturn.playerAddress = new playerAddress[1];
                objReturn.playerAddress[0] = new playerAddress();
                objReturn.playerAddress[0].addressLine1 = "1140 N. Town Center Drive";
                objReturn.playerAddress[0].addressLine2 = "Suite# 140";
                objReturn.playerAddress[0].addressCity = "Las Vegas";
                objReturn.playerAddress[0].stateProvCode = "NV";
                objReturn.playerAddress[0].postCode = "89144";
            }

            if (getPlayerInfo1.includePhones)
            {
                objReturn.playerPhone = new playerPhone[2];
                objReturn.playerPhone[0] = new playerPhone();
                objReturn.playerPhone[0].phoneNumber = "1234567890";
                objReturn.playerPhone[0].phoneType = "S2S_home";
                objReturn.playerPhone[1] = new playerPhone();
                objReturn.playerPhone[1].phoneNumber = "9876543210";
                objReturn.playerPhone[1].phoneType = "S2S_business";
            }

            XmlDocument doc = new XmlDocument();
            List<XmlAttribute> AnyAttributes = new List<XmlAttribute>();

            XmlAttribute pointsToNextTierLevelAtribute = doc.CreateAttribute("ns13", "pointsToNextTierLevel", "http://services.business.mohegansun.com");
            pointsToNextTierLevelAtribute.Value = "12345"; // pointsToNextTier.ToString();
            AnyAttributes.Add(pointsToNextTierLevelAtribute);

            objReturn.playerProfile[0].AnyAttr = AnyAttributes.ToArray<XmlAttribute>();

            try
            {
                List<XmlElement> AnyXmlElement = new List<XmlElement>();

                if (includeBalance && getPlayerInfo1.playerId.Contains("3371240"))
                {
                    /*
                    <ns11:playerAccount ns11:accountId="1000390"
                        ns11:accountType="S2S_creditLine" ns11:currencyCode="S2S_note"
                        ns11:withdrawOk="true" />
                    */
                    XmlElement creditLineElement = doc.CreateElement("ns11", "playerAccount", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    XmlAttribute accountIdAttr = doc.CreateAttribute("ns11", "accountId", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    XmlAttribute accountTypeAttr = doc.CreateAttribute("ns11", "accountType", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    XmlAttribute currencyCodeAttr = doc.CreateAttribute("ns11", "currencyCode", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    XmlAttribute withdrawOkAttr = doc.CreateAttribute("ns11", "withdrawOk", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    accountIdAttr.Value = accountId;
                    accountTypeAttr.Value = "S2S_creditLine";
                    currencyCodeAttr.Value = "S2S_note";
                    withdrawOkAttr.Value = "true";
                    creditLineElement.Attributes.Append(accountIdAttr);
                    creditLineElement.Attributes.Append(accountTypeAttr);
                    creditLineElement.Attributes.Append(currencyCodeAttr);
                    creditLineElement.Attributes.Append(withdrawOkAttr);

                    AnyXmlElement.Add(creditLineElement);
                }

                // Need to check if we're going to include the balance with the includeBalance flag
                if (includeBalance)
                {
                    XmlElement _XmlElement = doc.CreateElement("ns11", "playerBalance", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");

                    XmlAttribute accountAvailability = doc.CreateAttribute("ns11", "accountAvailability", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    accountAvailability.Value = "-34721000";

                    _XmlElement.Attributes.Append(accountAvailability);

                    XmlAttribute accountBalance = doc.CreateAttribute("ns11", "accountBalance", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/pli");
                    accountBalance.Value = "-34722000";
                    _XmlElement.Attributes.Append(accountBalance);

                    AnyXmlElement.Add(_XmlElement);
                }

                objReturn.Any = AnyXmlElement.ToArray<XmlElement>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error :: " + ex.Message);
            }
            return objReturn;
        }

        public void createPlayerComment(out c_playerComment playerComment1, c_playerInfoList playerComment)
        {
            playerComment1 = new c_playerComment();
            playerComment1.commentActive = true;
        }

        public getPlayerBalancesForIdentifiedPeriodResponse getPlayerBalancesForIdentifiedPeriod(getPlayerBalancesForIdentifiedPeriod request)
        {
            return new getPlayerBalancesForIdentifiedPeriodResponse();


        }

        public long GetPlayerID(String universalID)
        {
            long playerId = 0;
            try
            {
                DBNullChecker checker = new DBNullChecker();

                var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["HostDB"].ConnectionString);
                conn.Open();

                var cmd = new SqlCommand("dbo.usp_UC_PL_Player_Get", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("UniversalPlayerID", universalID);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    playerId = checker.GetLong(reader, 0, 0);
                }

                reader.Close(); // complete with this reader
                conn.Close();
            }
            catch (Exception)
            {
                playerId = 0;
            }

            return playerId;
        }
    }

    internal class TierInfo
    {
        public String TierID { get; set; }
        public String TierName { get; set; }
    }
}





