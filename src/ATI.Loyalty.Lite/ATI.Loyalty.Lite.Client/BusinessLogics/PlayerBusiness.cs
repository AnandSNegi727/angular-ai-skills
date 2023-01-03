using ATI.Loyalty.Lite.Client;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ScreenScrapingDLL.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ATI.Loyalty.Lite.Client.BusinessLogics
{
    public class PlayerBusiness : IPlayerBusiness
    {
        private readonly IClientManagerWrapper _configWrapper = null;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerBusiness"/> class.
        /// </summary>
        public PlayerBusiness()
        {
            _configWrapper = new ClientManagerWrapper();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerBusiness"/> class.
        /// </summary>
        /// <param name="configWrapper">The configuration wrapper.</param>
        public PlayerBusiness(IClientManagerWrapper configWrapper)
        {
            _configWrapper = configWrapper;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Searches the player.
        /// </summary>
        /// <param name="player">The player.</param>
        /// <returns></returns>
        public List<PlayerSearch> SearchPlayer(PlayerInfo player)
        {

            _configWrapper.LogEvent(LogLevel.INFO, "Saving Search Parameters.");
            if (App.ScreenScrapEnabled)
            {
                _configWrapper.LoadProcess();
            }

            _configWrapper.LogEvent(LogLevel.INFO, "Search parameters loaded. Invoking clientmanager search function.");

            List<PlayerSearch> players = _configWrapper.SearchPlayer(player);
            _configWrapper.LogEvent(LogLevel.INFO, "search function invoke complete.");

            return players;
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="universalId">The universal identifier.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="firstName">The first name.</param>
        /// <param name="middleInitialName">Initial name of the middle.</param>
        /// <param name="cityName">Name of the city.</param>
        /// <param name="dob">The dob.</param>
        /// <returns></returns>
        public PlayerInfo GetPlayerInfo(string universalId, string lastName, string firstName, string middleInitialName, string cityName, string dob, string emailAddress, string phoneNumber, bool includeArchived)
        {
            PlayerInfo Player = new PlayerInfo();
            List<PlayerSearch> plSearchList = new List<PlayerSearch>();           
            string externalPlayerID = string.Empty;
            Player.UniversalPlayerId = (universalId.Trim() == string.Empty) ? null : universalId;
            string pName = firstName.Contains("'") ? Regex.Replace(firstName, @"(')", "''") : firstName;
            pName = pName.Contains(",") ? Regex.Replace(pName, @"(,)", "€") : pName;
            Player.IncludeArchived = includeArchived;

            if (!string.IsNullOrEmpty(Player.UniversalPlayerId))
            {
                Player.UniversalPlayerId = AdjustUniversalPlayerIdLength(Player.UniversalPlayerId.Trim(), out externalPlayerID);
                plSearchList = SearchPlayer(Player);
            }

            if (!string.IsNullOrEmpty(Player.UniversalPlayerId) && plSearchList!=null && plSearchList.Count == 0)
            {              
                Player.FirstName = Player.LastName = universalId;
                Player.UniversalPlayerId = null;
            }
            else
            {
                Player.LastName = !string.IsNullOrEmpty(pName) && pName.Length > 1 ? pName : null;
                Player.FirstName = !string.IsNullOrEmpty(pName) && pName.Length > 1 ? pName : null; 
                Player.MiddleName = string.IsNullOrEmpty(pName) ? null : pName;                 
            }
            
            if(!string.IsNullOrEmpty(Player.FirstName) && Player.FirstName.Contains("€"))
            {
                Player.FirstName = Regex.Replace(Player.FirstName, @"(€)", ",");
            }

            if (!string.IsNullOrEmpty(Player.LastName) && Player.LastName.Contains("€"))
            {
                Player.LastName = Regex.Replace(Player.LastName, @"(€)", ",");
            }

            Player.City = (cityName.Trim() == string.Empty) ? null : cityName;
           
            Player.DateOfBirth = string.IsNullOrEmpty(dob) ? DateTime.MinValue : Convert.ToDateTime(dob);
            Player.EmailAddress = (emailAddress.Trim() == string.Empty) ? null : emailAddress;
            Player.PhoneNumber = (phoneNumber.Trim() == string.Empty) ? null : phoneNumber;
            Player.RecordCount = 10;            
            return Player;
        }

        public string AdjustUniversalPlayerIdLength(string strUnivPlayerId, out string externalPlayerID)
        {
            ClientManager clientmgr = new ClientManager();
            externalPlayerID = string.Empty;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;

            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                if (ClientManager.IsEncoreSearch)
                    return clientmgr.GetUniversalPlayerByEncoreID(strUnivPlayerId);

                if (ClientManager.IsAccountDigitConversion && strUnivPlayerId.Length <= 9)
                {
                    strUnivPlayerId = strUnivPlayerId.PadLeft(9, '0');
                    externalPlayerID = strUnivPlayerId;
                    strUnivPlayerId = clientmgr.ConvertFromNineDigitPlayerID(strUnivPlayerId);
                }
                else
                {

                    LeftPart = strUnivPlayerId.Trim().Substring(0, 2);
                    RightPart = strUnivPlayerId.Trim().Substring(2);
                    if (RightPart.Length < 9)
                    {
                        RightPart = RightPart.PadLeft(9, '0');

                    }
                    else if (RightPart.Length > 9)
                    {
                        RightPart = RightPart.Substring(RightPart.Length - 9);
                    }
                    strUnivPlayerId = LeftPart + RightPart;
                }
            }
            return strUnivPlayerId;
        }

        #endregion
    }
}
