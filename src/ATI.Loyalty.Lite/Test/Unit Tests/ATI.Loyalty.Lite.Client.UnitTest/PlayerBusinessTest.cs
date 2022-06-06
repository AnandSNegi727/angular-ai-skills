using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using HALo.SideCar.Client.Interfaces;
using HALo.SideCar.Entity;
using HALo.SideCar.Client.BusinessLogics;
using ATI.Loyalty.Lite.Client.Manager;
using System.Collections.Generic;
using HALo.SideCar.Client;
using ATI.Loyalty.Lite.Client;

namespace SideCar.Client.UnitTest
{
    [TestClass]
    public class PlayerBusinessTest
    {
        #region Private variables

        private Mock<IClientManagerWrapper> _wrapper = null;
        private IPlayerBusiness _playerBusiness = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _wrapper = new Mock<IClientManagerWrapper>();
            _playerBusiness = new PlayerBusiness(_wrapper.Object);


        }

        #endregion 

        #region Test Methods

        /// <summary>
        /// Gets the player information test when no error.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_NoError()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Sharma", "Test", "K", "Las Vegas", "1990-07-07 00:00:00","test@gmail.com","9999999999",false);

            //Assert
            Assert.AreEqual(player.UniversalPlayerId, "MA000000001");
        }

        /// <summary>
        /// Gets the player information test when universal identifier is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_UniversalId_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("", "Sharma", "Test", "K", "Las Vegas", "1990-07-07 00:00:00","test@gmail.com","9999999999",false);

            //Assert
            Assert.IsNull(player.UniversalPlayerId);
        }

        /// <summary>
        /// Gets the player information test when last name is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_LastName_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "", "", "", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.IsNull(player.LastName);
        }

        /// <summary>
        /// Gets the player information test when first name is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_FirstName_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Test", "", "K", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.IsNull(player.FirstName);
        }

        /// <summary>
        /// Gets the player information test when middle name is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_MiddleName_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "", "", "", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.IsNull(player.MiddleName);
        }

        /// <summary>
        /// Gets the player information test when city is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_City_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Test", "T", "K", "", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.IsNull(player.City);
        }

        /// <summary>
        /// Gets the player information test when dob is empty.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_DOB_IsEmpty()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Test", "T", "K", "Las Vegas", null, "test@gmail.com", "9999999999",false);

            //Assert
            Assert.AreEqual(Convert.ToDateTime(player.DateOfBirth), DateTime.MinValue);
        }

        /// <summary>
        /// Gets the player information test when last name contains apostrophe.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_LastName_Contains_Apostrophe()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Sha'rma", "Test", "K", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.AreEqual(player.LastName, "Test");
        }

        /// <summary>
        /// Gets the player information test when first name contains apostrophe.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_When_FirstName_Contains_Apostrophe()
        {
            //Act
            PlayerInfo player = _playerBusiness.GetPlayerInfo("MA000000001", "Sharma", "Te'st", "K", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Assert
            Assert.AreEqual(player.FirstName, "Te''st");
        }
       

        /// <summary>
        /// Gets the player information test search player when no error.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_SearchPlayer_When_NoError()
        {   //Arrange
            List<PlayerSearch> players = new List<PlayerSearch>();
            players.Add(new PlayerSearch
            {
                UniversalPlayerId = "MA000000001",
                DateOfBirth = Convert.ToDateTime("1990-05-05 00:00:00"),
                FirstName = "AAA",
                LastName = "BBB",
                MiddleName = "K"
            });

            _wrapper.Setup(x => x.LogEvent(It.IsAny<LogLevel>(), It.IsAny<string>()));
            _wrapper.Setup(x => x.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(players);

            PlayerInfo playerInfo = _playerBusiness.GetPlayerInfo("MA000000001", "Sharma", "Test", "K", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Act
            List<PlayerSearch> searchplayers = _playerBusiness.SearchPlayer(playerInfo);

            //Assert
            _wrapper.Verify(x => x.LogEvent(It.IsAny<LogLevel>(), It.IsAny<string>()), Times.AtLeast(3));

            Assert.AreEqual(searchplayers.Count, 1);
        }


        /// <summary>
        /// Gets the player information test search player when no error and screen scrap enabled.
        /// </summary>
        [TestMethod]
        public void GetPlayerInfoTest_SearchPlayer_When_NoError_And_ScreenScrapEnabled()
        {   //Arrange
            List<PlayerSearch> players = new List<PlayerSearch>();
            players.Add(new PlayerSearch
            {
                UniversalPlayerId = "MA000000001",
                DateOfBirth = Convert.ToDateTime("1990-05-05 00:00:00"),
                FirstName = "AAA",
                LastName = "BBB",
                MiddleName = "K"
            });
            App.ScreenScrapEnabled = true;
            _wrapper.Setup(x => x.LogEvent(It.IsAny<LogLevel>(), It.IsAny<string>()));
            _wrapper.Setup(x => x.LoadProcess());
            _wrapper.Setup(x => x.SearchPlayer(It.IsAny<PlayerInfo>())).Returns(players);


            PlayerInfo playerInfo = _playerBusiness.GetPlayerInfo("MA000000001", "Sharma", "Test", "K", "Las Vegas", "1990-07-07 00:00:00", "test@gmail.com", "9999999999",false);

            //Act
            List<PlayerSearch> searchplayers = _playerBusiness.SearchPlayer(playerInfo);

            //Assert
            _wrapper.Verify(x => x.LogEvent(It.IsAny<LogLevel>(), It.IsAny<string>()), Times.AtLeast(3));
            _wrapper.Verify(x => x.LoadProcess(), Times.AtLeast(2));
            Assert.AreEqual(searchplayers.Count, 1);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _wrapper = null;
            _playerBusiness = null;
        }
        #endregion
    }
}
