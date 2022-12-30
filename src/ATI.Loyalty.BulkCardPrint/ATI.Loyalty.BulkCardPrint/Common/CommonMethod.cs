using System;
using System.Configuration;
using ATI.Loyalty.Common.CardPrinter;
using BulkCardPrintCardPrint.DAL;
using BulkCardPrintCardPrint.Entities;

namespace BulkCardPrintCardPrint.Common
{
    public class CommonMethod
    {
        public static bool ProcessOpenCardPrint(string track1Number, string track2Number, PlayerInfo _playerInfo)
        {
            bool printResult;
            string OCPPrinterIP = ConfigurationManager.AppSettings["OCPPrinterIP"];
            string OCPPrinterPort = ConfigurationManager.AppSettings["OCPPrinterPort"];
            string OCP_STX = ConfigurationManager.AppSettings["STX"];
            string OCP_ETX = ConfigurationManager.AppSettings["ETX"];
            string OCP_DELIMITER = ConfigurationManager.AppSettings["DELIMITER"];
            var canprint = CardBatchDAL.CanPrintExpireDate(_playerInfo.PlayerProfileId);
            var standardTierExpiration = GetTierExpirationDate_OCP(canprint, _playerInfo.ExpirationDate.ToString());
            OpenCardPrinterProcessor openCardPrinter = new OpenCardPrinterProcessor(track1Number, track2Number, _playerInfo.MIDDLENAME, _playerInfo.IdentificationValue, standardTierExpiration, OCPPrinterIP, OCPPrinterPort, OCP_STX, OCP_ETX, OCP_DELIMITER);
            openCardPrinter.Print();
            printResult = true;
            CardBatchDAL.CardPrintAcitvityLog(Convert.ToString(_playerInfo.PlayerProfileId), _playerInfo.EnrollmentPropertyId.ToString(), App.CurrentUserId, false); //  logged the card print activity
            return printResult;
        }

        private static string GetTierExpirationDate_OCP(bool canprint, string expirationdate)
        {
            string resultdate = string.Empty;
            string dateformat = ConfigurationManager.AppSettings["OCP_DATEFORMAT"]; ;
            string expdate_label = ConfigurationManager.AppSettings["OCP_DATELABEL"];
            if (string.IsNullOrWhiteSpace(dateformat)) { dateformat = "MM/dd/yy"; }

            DateTime expDate = string.IsNullOrEmpty(expirationdate) ? DateTime.MinValue : Convert.ToDateTime(expirationdate);
            if (canprint)
            {
                resultdate = expdate_label + (expDate == DateTime.MinValue ? string.Empty : string.IsNullOrEmpty(dateformat) ? expDate.ToString() : expDate.ToString(dateformat));
            }
            else
            {
                resultdate = string.Empty;
            }
            return resultdate;
        }
    }
}
