using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.DAL.Interfaces;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.Manager
{
    /// <summary>
    /// Function Authorization Manager Class.
    /// </summary>
    public class FunctionAuthorizationManager
    {
        #region Private Variables
        private IOverrideDAL _dal = null;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionAuthorizationManager"/> class.
        /// </summary>
        public FunctionAuthorizationManager()
        {
            _dal = new OverrideDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionAuthorizationManager"/> class.
        /// </summary>
        /// <param name="dal">The dal.</param>
        public FunctionAuthorizationManager(IOverrideDAL dal)
        {
            _dal = dal;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets the type of the override.
        /// </summary>
        /// <param name="overRideType">Type of the over ride.</param>
        /// <returns></returns>
        public UC_X_OverrideType GetOverrideType(OverRideType overRideType)
        {
            List<UC_X_OverrideType> overrideTypeList = _dal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType));
            UC_X_OverrideType overrideType = new UC_X_OverrideType();

            //Check if we have results from the database, if not lets assume everything as true.
            overrideType = overrideTypeList != null && overrideTypeList.Count > 0 ?
                                overrideTypeList.FirstOrDefault() : new UC_X_OverrideType()
                                {
                                    ShowComment = true,
                                    ShowPassword = true,
                                    ShowReason = true,
                                    RequireComment = true,
                                    RequirePassword = true,
                                    RequireReason = true
                                };

            return overrideType;
        }
        #endregion
    }
}