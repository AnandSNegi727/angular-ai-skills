using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HALo.SideCar.Business;
using HALo.SideCar.Entity;
using ATI.Loyalty.Common.Authentication;

namespace SideCarHostConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var obj = PlayerInformationSyncManager.GetPlayerInformationSyncData("A2000024821");

            foreach(var item in obj.Properties)
                Console.WriteLine(item.PropertyName);

            var props = new List<propertyIdDet>();
            props.Add(new propertyIdDet { PropertyID = 1, PropertyName = "Mohegan" });

            PlayerInformationSyncManager.SyncPlayer("G1003365001",props);

            var resp = PushEnrollmentManager.GetPushEnrollmentData("A1002470219");
            foreach(var item in resp.Properties)
                Console.WriteLine(item.PropertyName);

            PushEnrollmentManager.PushEnrollment("A1002470219", new propertyIdDet { PropertyID =1 , PropertyName = "Mohegan" });

            Console.WriteLine("Done");
            Console.ReadLine();
        }
     
    }
}
