using ATI.Loyalty.Common.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Business.Models
{
    public class PropertyPlayerFlags
    {
        public string PropertyName { get; set; }
        public string PlayerFlagJson { private get; set; }
        public bool Active { get; set; }
        public string PropertyBuckets
        {
            get
            {
                var buckets = string.Empty;
                try
                {
                    if (!string.IsNullOrEmpty(this.PlayerFlagJson))
                    {
                        buckets = Convert.ToString(JArray.Parse(this.PlayerFlagJson)?.FirstOrDefault()?.SelectToken("Value"));
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    buckets = string.Empty;
                }

                return buckets ?? string.Empty;
            }
        }
    }
}
