using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using QuickMerge.Wrappers;
using System.Collections.Generic;
using QuickMerge.Business.SyncPlayer;
using ATI.Loyalty.Common.Shared;

namespace QuickMerge.UnitTest.Business
{
    [TestClass]
    public class ATIAddressScrubberTest
    {
        #region Private Variables

        /// <summary>
        /// The data access layer
        /// </summary>
        private Mock<IPennUnivDBDBWrapper> _dataAccessLayer = null;

        /// <summary>
        /// The property utils wrapper
        /// </summary>
        private Mock<IPropertyUtilsWrapper> _propertyUtilsWrapper = null;

        /// <summary>
        /// The address scrubber
        /// </summary>
        private ATIAddressScrubber _addressScrubber = null;

        /// <summary>
        /// The property identifier
        /// </summary>
        private long _propertyId = 0;

        /// <summary>
        /// The addresstype
        /// </summary>
        UC_X_AddressType _addresstype = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _dataAccessLayer = new Mock<IPennUnivDBDBWrapper>();
            _propertyUtilsWrapper = new Mock<IPropertyUtilsWrapper>();

            _addresstype = new UC_X_AddressType()
            {
                Active = true,
                AddressType = "Work",
                AddressTypeDesc = "Work desc",
                AddressTypeID = 1,
                AddressTypeMasterID = 1,
                CreatedBy = "Test User",
                CreatedDate = DateTime.Now,
                PropertyID = 1,
                UpdatedBy = "Test User",
                UpdatedDate = DateTime.Now
            };


            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _dataAccessLayer = null;
            _propertyUtilsWrapper = null;
            _addressScrubber = null;
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the validate addresses is ati property.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsATIProperty()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {
                Active = true,
                Address1 = "Address1",
                Address2 = "Address2",
                Address3 = "Address3",
                AddressTypeID = 1,
                City = "Noida",
                CountryCodeID = 02,
                CreatedBy = "Test User",
                CreatedDate = DateTime.Now,
                OptIn = true,
                PlayerAddrID = 3,
                PlayerID = 1000000,
                Preferred = true,
                Primary = true,
                Returned = false,
                StateCodeID = 01,
                UpdatedBy = "Test User",
                UpdatedDate = DateTime.Now,
                ZipCode = "2012345",
                ZipPlusFour = "1234"
            }
        };

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(true);

            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long>(), null, null, It.IsAny<bool?>(), It.IsAny<DateTime?>(), null, It.IsAny<DateTime?>(), null, It.IsAny<long?>())).Returns(_addresstype);
            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            Assert.AreEqual("Address1", response[0].Address1);
        }

        /// <summary>
        /// Executes the validate addresses is bally property with home address.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsBallyProperty_With_Home_Address()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {
                Active = true,
                Address1 = "Address1",
                Address2 = "Address2",
                Address3 = "Address3",
                AddressTypeID = 1,
                City = "Noida",
                CountryCodeID = 02,
                CreatedBy = "Test User",
                CreatedDate = DateTime.Now,
                OptIn = true,
                PlayerAddrID = 3,
                PlayerID = 1000000,
                Preferred = true,
                Primary = true,
                Returned = false,
                StateCodeID = 01,
                UpdatedBy = "Test User",
                UpdatedDate = DateTime.Now,
                ZipCode = "2012345",
                ZipPlusFour = "1234"
            }
        };

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long>(), null, null, It.IsAny<bool?>(), It.IsAny<DateTime?>(), null, It.IsAny<DateTime?>(), null, It.IsAny<long?>())).Returns(_addresstype);
            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);


            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            Assert.AreEqual(2, response.Count);
        }

        /// <summary>
        /// Executes the validate addresses is bally property with other address.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsBallyProperty_With_Other_Address()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address1",    Address2 = "Address2", Address3 = "Address3", AddressTypeID = 1,City = "Noida",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = true,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012345", ZipPlusFour = "1234"
                }
            };

              _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long?>(), null, null, null, null, null, null, null, It.IsAny<long?>())).Returns(_addresstype);
            _addresstype.AddressTypeMasterID = 2;
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);

            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            Assert.AreEqual(1, response.Count);
        }

        /// <summary>
        /// Executes the validate addresses is bally property with address is more then 1 and address not have primary value.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsBallyProperty_With_Address_Is_Morethen_1_and_address_NotHave_PrimaryValue()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address1",    Address2 = "Address2", Address3 = "Address3", AddressTypeID = 1,City = "Noida",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = false,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012345", ZipPlusFour = "1234"
                },
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address11",    Address2 = "Address21", Address3 = "Address31", AddressTypeID = 1,City = "Noida1",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = false,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012342", ZipPlusFour = "1234"
                }
            };

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long?>(), null, null, null, null, null, null, null, It.IsAny<long?>())).Returns(_addresstype);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);
            _dataAccessLayer.Setup(fake => fake.usp_UC_L_LawsProcessLog_Insert(It.IsAny<DateTime?>(),It.IsAny<long?>(), It.IsAny<long?>(),null, It.IsAny<long?>(),null,null,null,null,It.IsAny<string>())).Returns(1);
       
            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            _dataAccessLayer.Verify(fake => fake.usp_UC_L_LawsProcessLog_Insert(It.IsAny<DateTime?>(), It.IsAny<long?>(), It.IsAny<long?>(), null, It.IsAny<long?>(), null, null, null, null, It.IsAny<string>()),Times.Once);
            Assert.AreEqual(2, response.Count);
        }

        /// <summary>
        /// Executes the validate addresses is bally property with address is more then 1 and address has primary first value.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsBallyProperty_With_Address_Is_Morethen_1_and_address_Has_Primary_First_Value()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address1",    Address2 = "Address2", Address3 = "Address3", AddressTypeID = 1,City = "Noida",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = true,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012345", ZipPlusFour = "1234"
                },
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address11",    Address2 = "Address21", Address3 = "Address31", AddressTypeID = 1,City = "Noida1",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = false,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012342", ZipPlusFour = "1234"
                }
            };

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long?>(), null, null, null, null, null, null, null, It.IsAny<long?>())).Returns(_addresstype);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);

            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            Assert.AreEqual(2, response.Count);
        }


        /// <summary>
        /// Executes the validate addresses is bally property with multiple address when primary address is business address.
        /// </summary>
        [TestMethod]
        public void Execute_ValidateAddresses_IsBallyProperty_With_MultipleAddress_When_PrimaryAddress_Is_Business_Address()
        {
            //Arrange
            List<UC_PL_Address> playerAddresses = new List<UC_PL_Address>()
            {
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address1",    Address2 = "Address2", Address3 = "Address3", AddressTypeID = 1,City = "Noida",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = false,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012345", ZipPlusFour = "1234"
                },
                new UC_PL_Address()
                {  Active = true,  Address1 = "Address11",    Address2 = "Address21", Address3 = "Address31", AddressTypeID = 1,City = "Noida1",CountryCodeID = 02,CreatedBy = "Test User",
                   CreatedDate = DateTime.Now,OptIn = true,PlayerAddrID = 3,PlayerID = 1000000,Preferred = true,Primary = true,Returned = false,StateCodeID = 01,
                   UpdatedBy = "Test User", UpdatedDate = DateTime.Now, ZipCode = "2012342", ZipPlusFour = "1234"
                }
            };

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(null, It.IsAny<long?>(), null, null, null, null, null, null, null, It.IsAny<long?>())).Returns(_addresstype);
            _addresstype.AddressTypeMasterID = 2;
            _dataAccessLayer.Setup(fake => fake.usp_UC_X_AddressType_GetFirst(It.IsAny<long?>(), null, null, null, null, null, null, null, null, null)).Returns(_addresstype);

            _addressScrubber = new ATIAddressScrubber(_dataAccessLayer.Object, _propertyUtilsWrapper.Object, _propertyId);

            _propertyUtilsWrapper.Setup(fake => fake.IsATIProperty(It.IsAny<long>())).Returns(false);

            ////Act
            var response = _addressScrubber.ValidateAddresses(playerAddresses, null);

            ////Assert
            Assert.AreEqual(2, response.Count);
        }
        #endregion
    }
}
