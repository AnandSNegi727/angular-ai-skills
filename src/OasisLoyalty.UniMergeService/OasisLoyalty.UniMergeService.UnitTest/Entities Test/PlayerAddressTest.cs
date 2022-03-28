using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.UnitTest.Entities_Test
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class PlayerAddressTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The player address
        /// </summary>
        private PlayerAddress _playerAddress;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _playerAddress = new PlayerAddress();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the active.
        /// </summary>
        [TestMethod]
        public void TestActive()
        {
            //Arrange
            _playerAddress.Active = true;
            //Assert
            Assert.AreEqual(_playerAddress.Active, true);
        }

        /// <summary>
        /// Tests the Address 1.
        /// </summary>
        [TestMethod]
        public void TestAddress1()
        {
            _playerAddress.Address1 = TEST;
            Assert.AreEqual(_playerAddress.Address1, TEST);
        }

        /// <summary>
        /// Tests the Address 2.
        /// </summary>
        [TestMethod]
        public void TestAddress2()
        {
            _playerAddress.Address2 = TEST;
            Assert.AreEqual(_playerAddress.Address2, TEST);
        }

        /// <summary>
        /// Tests the Address 3.
        /// </summary>
        [TestMethod]
        public void TestAddress3()
        {
            _playerAddress.Address3 = TEST;
            Assert.AreEqual(_playerAddress.Address3, TEST);
        }

        /// <summary>
        /// Tests the Address Type
        /// </summary>
        [TestMethod]
        public void TestAddressType()
        {
            _playerAddress.AddressType = TEST;
            Assert.AreEqual(_playerAddress.AddressType, TEST);
        }

        /// <summary>
        /// Tests the address Type ID
        /// </summary>
        [TestMethod]
        public void TestAddressTypeID()
        {
            _playerAddress.AddressTypeID = 10;
            Assert.AreEqual(_playerAddress.AddressTypeID, 10);
        }

        /// <summary>
        /// Tests the authoriser ID.
        /// </summary>
        [TestMethod]
        public void TesAuthoriserID()
        {
            _playerAddress.authorizerID = TEST;
            Assert.AreEqual(_playerAddress.authorizerID, TEST);
        }

        /// <summary>
        /// Tests the bad.
        /// </summary>
        [TestMethod]
        public void TestBad()
        {
            _playerAddress.Bad = true;
            Assert.AreEqual(_playerAddress.Bad, true);
        }

        /// <summary>
        /// Tests the BarnagayID.
        /// </summary>
        [TestMethod]
        public void TestBarnagayID()
        {
            _playerAddress.BarnagayId = 10;
            Assert.AreEqual(_playerAddress.BarnagayId, 10);
        }

        /// <summary>
        /// Tests the City.
        /// </summary>
        [TestMethod]
        public void TestCity()
        {
            _playerAddress.City = TEST;
            Assert.AreEqual(_playerAddress.City, TEST);
        }

        /// <summary>
        /// Tests the City ID.
        /// </summary>
        [TestMethod]
        public void TestCityID()
        {
            _playerAddress.CityId = 10;
            Assert.AreEqual(_playerAddress.CityId, 10);
        }

        /// <summary>
        /// Tests the reference identifier.
        /// </summary>
        [TestMethod]
        public void TestCountryCode()
        {
            _playerAddress.CountryCode = TEST;
            Assert.AreEqual(_playerAddress.CountryCode, TEST);
        }

        /// <summary>
        /// Tests the created by.
        /// </summary>
        [TestMethod]
        public void TestCreatedBy()
        {
            _playerAddress.CreatedBy = TEST;
            Assert.AreEqual(_playerAddress.CreatedBy, TEST);
        }

        /// <summary>
        /// Tests the country code id.
        /// </summary>
        [TestMethod]
        public void TestCountryCodeID()
        {
            _playerAddress.CountryCodeID = 10;
            Assert.AreEqual(_playerAddress.CountryCodeID, 10);
        }

        /// <summary>
        /// Tests the created date.
        /// </summary>
        [TestMethod]
        public void TestCreatedDate()
        {
            _playerAddress.CreatedDate = DateTime.MinValue;
            Assert.AreEqual(_playerAddress.CreatedDate, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the global preference.
        /// </summary>
        [TestMethod]
        public void TestGlobalPreference()
        {
            _playerAddress.GlobalPrefrence = true;
            Assert.AreEqual(_playerAddress.GlobalPrefrence, true);
        }

        /// <summary>
        /// Tests the identifier.
        /// </summary>
        [TestMethod]
        public void TestID()
        {
            _playerAddress.ID = 10;
            Assert.AreEqual(_playerAddress.ID, 10);
        }

        /// <summary>
        /// Tests the temporary address.
        /// </summary>
        [TestMethod]
        public void TestTempAddress()
        {
            _playerAddress.IsTempAddress = true;
            Assert.AreEqual(_playerAddress.IsTempAddress, true);
        }

        /// <summary>
        /// Tests the municipality identifier.
        /// </summary>
        [TestMethod]
        public void TestMunicipalityID()
        {
            _playerAddress.MunicipalityId = 10;
            Assert.AreEqual(_playerAddress.MunicipalityId, 10);
        }

        /// <summary>
        /// Tests the optin.
        /// </summary>
        [TestMethod]
        public void TestOptin()
        {
            _playerAddress.OptIn = true;
            Assert.AreEqual(_playerAddress.OptIn, true);
        }

        /// <summary>
        /// Tests the player identifier.
        /// </summary>
        [TestMethod]
        public void TestPlayerID()
        {
            _playerAddress.PlayerId = 10;
            Assert.AreEqual(_playerAddress.PlayerId, 10);
        }

        /// <summary>
        /// Tests the preferred.
        /// </summary>
        [TestMethod]
        public void TestPreferred()
        {
            _playerAddress.Preferred = true;
            Assert.AreEqual(_playerAddress.Preferred, true);
        }

        /// <summary>
        /// Tests the primary.
        /// </summary>
        [TestMethod]
        public void TestPrimary()
        {
            _playerAddress.Primary = true;
            Assert.AreEqual(_playerAddress.Primary, true);
        }

        /// <summary>
        /// Tests the property identifier.
        /// </summary>
        [TestMethod]
        public void TestPropertyID()
        {
            _playerAddress.PropertyId = 10;
            Assert.AreEqual(_playerAddress.PropertyId, 10);
        }

        /// <summary>
        /// Tests the source.
        /// </summary>
        [TestMethod]
        public void TestSource()
        {
            _playerAddress.Source = TEST;
            Assert.AreEqual(_playerAddress.Source, TEST);
        }

        /// <summary>
        /// Tests the source property identifier.
        /// </summary>
        [TestMethod]
        public void TestSourcePropertyID()
        {
            _playerAddress.sourcePropertyID = 10;
            Assert.AreEqual(_playerAddress.sourcePropertyID, 10);
        }

        /// <summary>
        /// Tests the state code.
        /// </summary>
        [TestMethod]
        public void TestStateCode()
        {
            _playerAddress.StateCode = TEST;
            Assert.AreEqual(_playerAddress.StateCode, TEST);
        }

        /// <summary>
        /// Tests the state code identifier.
        /// </summary>
        [TestMethod]
        public void TestStateCodeID()
        {
            _playerAddress.StateCodeID = 10;
            Assert.AreEqual(_playerAddress.StateCodeID, 10);
        }

        /// <summary>
        /// Tests the status.
        /// </summary>
        [TestMethod]
        public void TestStatus()
        {
            _playerAddress.Status = 'A';
            Assert.AreEqual(_playerAddress.Status, 'A');
        }

        /// <summary>
        /// Tests the temporary address end date time.
        /// </summary>
        [TestMethod]
        public void TestTempAddressEndDateTime()
        {
            _playerAddress.TempAddressEndDateTime = DateTime.MinValue;
            Assert.AreEqual(_playerAddress.TempAddressEndDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the temporary address start date time.
        /// </summary>
        [TestMethod]
        public void TestTempAddressStartDateTime()
        {
            _playerAddress.TempAddressStartDateTime = DateTime.MinValue;
            Assert.AreEqual(_playerAddress.TempAddressStartDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the updatedby.
        /// </summary>
        [TestMethod]
        public void TestUpdatedby()
        {
            _playerAddress.UpdatedBy = TEST;
            Assert.AreEqual(_playerAddress.UpdatedBy, TEST);
        }

        /// <summary>
        /// Tests the identifier.
        /// </summary>
        [TestMethod]
        public void TestIdentifier()
        {
            _playerAddress.UpdatedDate = DateTime.MinValue;
            Assert.AreEqual(_playerAddress.UpdatedDate, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the user identifier.
        /// </summary>
        [TestMethod]
        public void TestUserID()
        {
            _playerAddress.userId = TEST;
            Assert.AreEqual(_playerAddress.userId, TEST);
        }

        /// <summary>
        /// Tests the zip code.
        /// </summary>
        [TestMethod]
        public void TestZipCode()
        {
            _playerAddress.ZipCode = TEST;
            Assert.AreEqual(_playerAddress.ZipCode, TEST);
        }

        /// <summary>
        /// Tests the zip plus four.
        /// </summary>
        [TestMethod]
        public void TestZipPlusFour()
        {
            _playerAddress.ZipPlusFour = TEST;
            Assert.AreEqual(_playerAddress.ZipPlusFour, TEST);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _playerAddress = null;
        }
        #endregion
    }
}
