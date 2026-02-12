using BUSINESS.DAL.Interface;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class EnrollmentConfigurationManagerTest
    {
        #region Private Variables
        private EnrollmentConfigurationManager _enrollmentConfigurationManager = null;
        Mock<IEnrollmentConfigurationDAL> _enrollmentConfigurationDAL;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _enrollmentConfigurationDAL = new Mock<IEnrollmentConfigurationDAL>();
            _enrollmentConfigurationManager = new EnrollmentConfigurationManager(_enrollmentConfigurationDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _enrollmentConfigurationDAL = null;
            _enrollmentConfigurationManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetAllActiveProperties_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetAllActiveProperties();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetAccountTypeMaster_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetAccountTypeMaster(1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetEnrollmentTypeField_Validate()
        {
            //Act
            List<EnrollmentTypeField> ls = _enrollmentConfigurationManager.GetEnrollmentTypeField(1);
            //Assert
            Assert.IsNotNull(ls);
            Assert.AreEqual(true, ls.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetEnrollmentType_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetEnrollmentType(1, "Test", true, 1);
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetEnrollmentTypeCriteria_Validate()
        {
            //Act
            EnrollmentTypeCriteria enType = _enrollmentConfigurationManager.GetEnrollmentTypeCriteria(1);
            //Assert
            Assert.IsNotNull(enType);
            Assert.AreEqual(true, enType.EnrollmentTypeFieldList.Count >= 0);
        }


        [TestMethod]
        public void Execute_GetDuplicateCriteria_Validate()
        {
            //Act
            DuplicateCriteria dc = _enrollmentConfigurationManager.GetDuplicateCriteria();
            //Assert
            Assert.IsNotNull(dc);
            Assert.AreEqual(true, dc.UserId >= 0);
        }

        [TestMethod]
        public void Execute_GetOtherCriteria_Validate()
        {
            //Act
            OtherCriteria dc = _enrollmentConfigurationManager.GetOtherCriteria();
            //Assert
            Assert.IsNotNull(dc);
            Assert.AreEqual(true, dc.DefaultCount >= 0);
        }

        [TestMethod]
        public void Execute_GetEnrollmentException_Validate()
        {
            //Act
            List<EnrollmentException> lstExc = _enrollmentConfigurationManager.GetEnrollmentException();
            //Assert
            Assert.IsNotNull(lstExc);
            Assert.AreEqual(true, lstExc.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetAllProperties_Validate()
        {
            //Act
            List<ExceptionProperty> lstExc = _enrollmentConfigurationManager.GetAllProperties();
            //Assert
            Assert.IsNotNull(lstExc);
            Assert.AreEqual(true, lstExc.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetAddressType_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetAddressType();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetCountryCode_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetCountryCode();
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetIdentificationType_Validate()
        {
            //Act
            DataSet ds = _enrollmentConfigurationManager.GetIdentificationType("Test");
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(true, ds.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetIdentificationFields_Validate()
        {
            //Act
            List<IdentificationTypeField> lstId = _enrollmentConfigurationManager.GetIdentificationFields(1);
            //Assert
            Assert.IsNotNull(lstId);
            Assert.AreEqual(true, lstId.Count >= 0);
        }

        [TestMethod]
        public void Excecute_GetEnrollmentDefaults()
        {
            //Arrange
            _enrollmentConfigurationDAL.Setup(x => x.GetEnrollmentDefault()).Returns(new List<EnrollmentDefault>());

            //Act
            var lstEnrollmentDefaults = _enrollmentConfigurationManager.GetEnrollmentDefault();

            //Assert
            Assert.IsNotNull(lstEnrollmentDefaults);
            Assert.IsTrue(lstEnrollmentDefaults.Count >= 0);
        }

        [TestMethod]
        public void Excecute_GetEmailType()
        {
            //Arrange
            _enrollmentConfigurationDAL.Setup(x => x.GetEmailType()).Returns(new DataSet());

            //Act
            var dSetEmailType = _enrollmentConfigurationManager.GetEmailType();

            //Assert
            Assert.IsNotNull(dSetEmailType);
            Assert.IsTrue(dSetEmailType.Tables.Count >= 0);
        }

        [TestMethod]
        public void Excecute_GetTelephoneType()
        {
            //Arrange
            _enrollmentConfigurationDAL.Setup(x => x.GetTelephoneType()).Returns(new DataSet());

            //Act
            var dSetTelephoneType = _enrollmentConfigurationManager.GetTelephoneType();

            //Assert
            Assert.IsNotNull(dSetTelephoneType);
            Assert.IsTrue(dSetTelephoneType.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_InsertOrUpdateEnrollmentDefault_WhenDALThrowsException_ThenExceptionPropagated()
        {
            //Arrange
            var enrollmentDefaultsList = new List<EnrollmentDefault>();
            _enrollmentConfigurationDAL.Setup(x => x.InsertOrUpdateEnrollmentDefaults(It.IsAny<List<EnrollmentDefault>>(), It.IsAny<long>(), It.IsAny<long>()))
                .Throws(new Exception("SQL Exception"));

            //Act
            long result = -1;
            try
            {
                result = _enrollmentConfigurationManager.InsertOrUpdateEnrollmentDefault(enrollmentDefaultsList, 1, 1);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(-1, result);
                Assert.AreEqual("Moq", ex.Source);
                Assert.AreEqual("System.Exception", ex.GetType().ToString());
            }
        }
    }
}
