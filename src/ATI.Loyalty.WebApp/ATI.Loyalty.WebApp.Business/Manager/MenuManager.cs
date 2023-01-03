using System.Collections.Generic;
using System.Linq;
//using System.Web.Extensions;
using ATI.Loyalty.WebApp.Entity;


namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class MenuManager
    {
        #region GET ACCESS MENU
        /// <summary>
        /// The string main
        /// </summary>
        private static string StrMain;
        /// <summary>
        /// Gets or sets the query string.
        /// </summary>
        /// <value>
        /// The query string.
        /// </value>
        public string QueryString
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the stop codes.
        /// </summary>
        /// <value>
        /// The stop codes.
        /// </value>
        public string StopCodes
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the restriction codes.
        /// </summary>
        /// <value>
        /// The restriction codes.
        /// </value>
        public string RestrictionCodes
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the player identifier field.
        /// </summary>
        /// <value>
        /// The player identifier field.
        /// </value>
        public string PlayerIDField
        {
            get;
            set;
        }
        /// <summary>
        /// Gets this instance.
        /// </summary>
        /// <returns></returns>
        public List<MenuDetailsInfo> Get()
        {
            return MenuDAL.GetMenuDetail();
        }

        /// <summary>
        /// Gets the access menu.
        /// </summary>
        /// <param name="_ADGroupList">The ad group list.</param>
        /// <returns></returns>
        public List<MenuDetailsInfo> getAccessMenu(string _ADGroupList, bool isRestrictedPermission = false)
        {
            return MenuDAL.getAccessMenu(_ADGroupList, isRestrictedPermission);
        }

        #endregion

        /// <summary>
        /// Binds the data to explorer bar.
        /// </summary>
        /// <param name="_AdGroupList">The ad group list.</param>
        public void bindDataToExplorerBar(string _AdGroupList)
        {
            List<MenuDetailsInfo> lstMenuDetailsInfo = new List<MenuDetailsInfo>();

            lstMenuDetailsInfo = getAccessMenu(_AdGroupList, false);
            var _LMenuNames = from _MId in lstMenuDetailsInfo where _MId.ParentAccessMenuId == 0 && _MId.HasAccess == "Y" select _MId;
            foreach (var _RootMenus in _LMenuNames)
            {
                DrawGroupsToMenuBar(lstMenuDetailsInfo,  _RootMenus.AccessMenuId, _RootMenus.MenuName, _RootMenus.DisplayName);
            }
        }



        /// <summary>
        /// Draws the groups to menu bar.
        /// </summary>
        /// <param name="lstMenuDetailsInfo">The LST menu details information.</param>
        /// <param name="_AccessMenuId">The access menu identifier.</param>
        /// <param name="_MenuName">Name of the menu.</param>
        /// <param name="_DisplayName">The display name.</param>
        public void DrawGroupsToMenuBar(List<MenuDetailsInfo> lstMenuDetailsInfo, long _AccessMenuId, string _MenuName, string _DisplayName)
        {
            StrMain = StrMain + "<li><a href='javascript:toggle1(" + _AccessMenuId + ");' id='main-nav-" + _AccessMenuId + "'  class='main-nav'>" + _DisplayName + "</a>";
            StrMain = StrMain + "<div id='sub-nav-" + _AccessMenuId + "'></div></li>";
        }


        

        #region DRAW CHILDSUBMENU

        #endregion
    }
}
