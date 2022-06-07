using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.Manager
{
    public class RainmakerPropertyManager
    {
        public List<RainmakerPropConfig> GetRainmakerProperty(long? propertyId=null, bool? isAll = false )
        {
            return RainmakerPropertyConfigurationDAL.GetRainmakerProperty(propertyId, isAll);
        }
        public List<RainmakerPropConfigGroup> GetRainmakerPropertyGroup(long? groupPropertID=null,long? propertyId=null)
        {
            return RainmakerPropertyConfigurationDAL.GetRainmakerPropertyGroup(groupPropertID, propertyId);
        }
        public long InsUpdRainmakerProperty(RainmakerPropConfig objRainmakerProperty)
        {
            return RainmakerPropertyConfigurationDAL.RainmakerPropertyInsUpd(objRainmakerProperty);
        }
        public long RainmakerPropertyGroupInsUpd(RainmakerPropConfigGroup objRainmakerPropertyGroup)
        {
            return RainmakerPropertyConfigurationDAL.RainmakerPropertyGroupInsUpd(objRainmakerPropertyGroup);
        }
        public List<RainmakerPropConfig> GetRainmakerPropertyList(long? propertyId=null)
        {
            return RainmakerPropertyConfigurationDAL.GetRainmakerPropertyList(propertyId);
        }
        

    }
}
