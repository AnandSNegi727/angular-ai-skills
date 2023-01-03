using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.DAL.Interfaces
{
    /// <summary>
    /// IOverrideDAL Interface.
    /// </summary>
    public interface IOverrideDAL
    {
        #region Interface Methods
        /// <summary>
        /// Gets the uc x override type list.
        /// </summary>
        /// <param name="OverrideTypeID">The override type identifier.</param>
        /// <returns></returns>
        List<UC_X_OverrideType> GetUC_X_OverrideTypeList(long? OverrideTypeID);

        /// <summary>
        /// Updates the type of the uc x override.
        /// </summary>
        /// <param name="OverrideTypeId">The override type identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="Active">The active.</param>
        /// <param name="OverrideType">Type of the override.</param>
        /// <param name="OverrideTypeDesc">The override type desc.</param>
        /// <param name="ShowPassword">The show password.</param>
        /// <param name="RequirePassword">The require password.</param>
        /// <param name="ShowReason">The show reason.</param>
        /// <param name="RequireReason">The require reason.</param>
        /// <param name="ShowComment">The show comment.</param>
        /// <param name="RequireComment">The require comment.</param>
        /// <param name="ShowPlayerPIN">The show player pin.</param>
        /// <param name="RequirePlayerPIN">The require player pin.</param>
        /// <returns></returns>
        long UpdateUC_X_OverrideType(long OverrideTypeId, string UpdatedBy = null,
            bool? Active = null, string OverrideType = null, string OverrideTypeDesc = null, bool? ShowPassword = null,
            bool? RequirePassword = null, bool? ShowReason = null, bool? RequireReason = null, bool? ShowComment = null,
            bool? RequireComment = null, bool? ShowPlayerPIN = null, bool? RequirePlayerPIN = null, bool? IsActiveSecondaryUserAuthorization = null);

        long AddOrUpdateOverrideTypeReason(List<OverrideReasonDetail> overrideReasonDetails, long userId, long menuId);

        List<OverrideReasonDetail> GetOverrideReasonList(long OverrideTypeID);
        #endregion
    }
}
