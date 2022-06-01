using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class AuthorizeNetwork
    {
        public long NetworkId { get; set; }

        public string NetworkAddress { get; set; }
        
        public string DisplayNetworkAddress 
        {
            get
            {
                if (!string.IsNullOrEmpty(NetworkAddress))
                {
                    string address = string.Empty;
                    string[] ips = NetworkAddress.Split('.');
                    if (ips.Length < 2)
                        return ips[0] + ".x.x.x";
                    if (ips.Length < 3)
                        return ips[0] + "." + (string.IsNullOrEmpty(ips[1])?"x":ips[1]) + ".x.x";
                    if (ips.Length < 4)
                        return ips[0] + "." + ips[1] + "." + (string.IsNullOrEmpty(ips[2]) ? "x" : ips[2]) + ".x";
                    if(ips.Length >= 4)
                        return ips[0] + "." + ips[1] + "." + ips[2] + "." + (string.IsNullOrEmpty(ips[3]) ? "x" : ips[3]);

                }
                return "x.x.x.x";
            }       
        }

        public string NetworkDescription { get; set; }

        public byte[] NetworkGraphics { get; set; }

        public bool Active { get; set; }

        public string TransactionBy { get; set; }

        public string NetworkIP1
        {
            get {
                return DisplayNetworkAddress.Split('.')[0] == "x" ? string.Empty : DisplayNetworkAddress.Split('.')[0];
            }
        }

        public string NetworkIP2
        {
            get
            {
                return DisplayNetworkAddress.Split('.')[1] == "x" ? string.Empty : DisplayNetworkAddress.Split('.')[1];
            }
        }

        public string NetworkIP3
        {
            get
            {
                return DisplayNetworkAddress.Split('.')[2] == "x" ? string.Empty : DisplayNetworkAddress.Split('.')[2];
            }
        }

        public string NetworkIP4
        {
            get
            {
                return DisplayNetworkAddress.Split('.')[3] == "x" ? string.Empty : DisplayNetworkAddress.Split('.')[3];
            }
        }
    }
}
