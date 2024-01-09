using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerFlag
    {
        public long PlayerID { get; set; }
        public string FlagTypeName { get; set; }
        public bool Active { get; set; }
        public string PlayerFlagJson { get; set; }

        /// <summary>
        /// Deserialized Flag Json 
        /// </summary>        
        public PlayerFlagMetadata[] FlagDetail
        {
            get { return JsonConvert.DeserializeObject<PlayerFlagMetadata[]>(PlayerFlagJson); }          
        }

    }
    public class PlayerFlagMetadata
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public PlayerFlagDetail FlagDetail
        { 
            get { return JsonConvert.DeserializeObject<PlayerFlagDetail>(Value); } 
        }
    }
    public class PlayerFlagDetail
    {
        public DateTimeOffset AccountDTO { get; set; }
        public string AccountStatus { get; set; }
    }
}
