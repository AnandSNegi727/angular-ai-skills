using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Manager
{
    public class CustomButtonConfigurationManager
    {
        public long UpdateCustomButtonConfig(CustomButtonConfigurationEntity _customButtonConfig)
        {
            return CustomButtonConfigurationDAL.UpdateCustomButtonDetail(_customButtonConfig);
        }

        public  List<CustomButtonConfigurationEntity> GetCustomButtonDetail(CustomButtonConfigurationEntity obj)
        {
            return CustomButtonConfigurationDAL.GetCustomButtonDetail(obj);
        }

        public string GetCorpProp(string propertyID)
        {
            return CustomButtonConfigurationDAL.GetCorpProp(propertyID);
        }

        public string GetADGroupCorpProp(string userID)
        {
            return CustomButtonConfigurationDAL.GetADGroupCorpProp(userID);
        }

        public long IsPlayerExists(string universalPlayerID)
        {
            return CustomButtonConfigurationDAL.IsPlayerExists(universalPlayerID);
        }

        public bool IsCustomButtonActive(long Id,long functionId)
        {
            return true;
        }
    }
}
