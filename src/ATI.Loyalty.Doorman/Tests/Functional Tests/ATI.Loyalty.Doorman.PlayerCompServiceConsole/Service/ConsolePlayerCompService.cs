using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlayerCompServiceConsole.Service
{
    public class ConsolePlayerCompService : PlayerCompService
    {
        private long _compId = 1;

        public getNonGamingCompInfoResponse getNonGamingCompInfo(getNonGamingCompInfo request)
        {
            Console.WriteLine("getNonGamingCompInfo called");
            return new getNonGamingCompInfoResponse();
        }

        public issuePlayerCompResponse issuePlayerComp(issuePlayerComp request)
        {
            Console.WriteLine();
            Console.WriteLine("issuePlayerComp called");
            if (request.issuePlayerComp1 != null)
            {
                Console.WriteLine(String.Format("     numberOfPeople: {0} ", request.issuePlayerComp1.numberOfPeople));
                Console.WriteLine(String.Format("     enteredBy:      {0} ", request.issuePlayerComp1.enteredBy));
                Console.WriteLine(String.Format("     propertyId:     {0} ", request.issuePlayerComp1.propertyId));
                Console.WriteLine(String.Format("     transDateTime:  {0} ", request.issuePlayerComp1.transDateTime));

                if (request.issuePlayerComp1.playerCompDetail != null)
                {
                    Console.WriteLine(String.Format("     accountId:     {0} ", request.issuePlayerComp1.playerCompDetail.accountId));
                    Console.WriteLine(String.Format("     compAmount:    {0} ", request.issuePlayerComp1.playerCompDetail.compAmount));
                    Console.WriteLine(String.Format("     compDesc:      {0} ", request.issuePlayerComp1.playerCompDetail.compDesc));
                    Console.WriteLine(String.Format("     compLocId:     {0} ", request.issuePlayerComp1.playerCompDetail.compLocId));
                    Console.WriteLine(String.Format("     employeeId:    {0} ", request.issuePlayerComp1.playerCompDetail.employeeId));
                    Console.WriteLine(String.Format("     compPurposeId: {0} ", request.issuePlayerComp1.playerCompDetail.compPurposeId));
                }
                else
                    Console.WriteLine("request.issuePlayerComp1.playerCompDetail is NULL");
            }
            else
                Console.WriteLine("request.issuePlayerComp1 is NULL");

            Console.WriteLine();

            _compId++;

            if (ConfigInfo.ThrowSoapExceptionAtIssueComp)
                throw new Exception("Test Exception");

            if (ConfigInfo.ReturnZeroCompID)
                return new issuePlayerCompResponse { cPlayerCompAction = new c_playerCompAction { playerCompId = "0" } };

            if (ConfigInfo.ReturnNullCompID)
                return new issuePlayerCompResponse { cPlayerCompAction = new c_playerCompAction() };

            return new issuePlayerCompResponse { cPlayerCompAction = new c_playerCompAction { playerCompId = _compId.ToString() } };
        }

        public getNonGamingCompsResponse getNonGamingComps(getNonGamingComps request)
        {
            Console.WriteLine("getNonGamingComps called");
            return new getNonGamingCompsResponse();
        }

        public getCompCashDetailsResponse getCompCashDetails(getCompCashDetails request)
        {
            Console.WriteLine("getCompCashDetails called");
            return new getCompCashDetailsResponse();
        }

        public voidPlayerCompResponse voidPlayerComp(voidPlayerComp request)
        {
            Console.WriteLine("voidPlayerComp called");
            return new voidPlayerCompResponse();
        }
    }
}
