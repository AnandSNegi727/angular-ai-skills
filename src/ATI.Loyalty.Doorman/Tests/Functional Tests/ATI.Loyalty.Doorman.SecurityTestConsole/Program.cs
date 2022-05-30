using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using HA.HALo.Lounge.Data;
using HA.HALo.Lounge.Business.ActivityService;

namespace SecurityTestConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Properties.Settings settings = new Properties.Settings();

            //Cryptography crypto = new Cryptography();

            //HALoLoungeData.GetApplicationData();

            //if (HALoLoungeData.UserSecurityEnabled())
            //{

            //}

            //string user = HALoLoungeData.AuthUserName();
           // string password = HALoLoungeData.AuthPassword();
            string user = "houseadvWS";// HALoLoungeData.AuthUserName();
            string password = "hose13*adv";// HALoLoungeData.AuthPassword();

            Console.WriteLine("Hit enter to start");
            Console.ReadLine();

            try
            {
                Console.WriteLine("logging in using {0} / {1}", user, password);

                ActivityClient client = new ActivityClient("ActivityPort", settings.ActivityConsole);
                client.ClientCredentials.UserName.UserName = user;
                client.ClientCredentials.UserName.Password = password;
                
                String item = client.getAcscEnteredBy("G1", 654321);

                Console.WriteLine("return value: " + item);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unable to call activity service: " + ex.Message);
                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                    Console.WriteLine("inner exception: " + ex.Message);
                }
            }

            Console.ReadLine();
        }
    }
}
