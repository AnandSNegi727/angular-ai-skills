using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Business.Manager.Interface;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExclusionManagementManagerTest
    {
        #region Variable Declaration
        Mock<IExclusionManagementDAL> _exclusionDal;
        Mock<IExclusionManager> _exclusionManager;
        ExclusionManagementManager _manager;
        #endregion

        #region Constants
        private const string RESTRICTION_NAME = "Redeem Offer";
        private const string PROPERTY_NAME = "Scarlet PB";
        private const string EXCLUSION_PLAN_NAME = "Offer Ban";
        private const string EXCEPTION_NAME = "System.Exception";
        private const string SOURCE = "Moq";

        private const long IDENTITY_ONE = 1;
        #endregion


        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _exclusionDal = new Mock<IExclusionManagementDAL>();
            _exclusionManager = new Mock<IExclusionManager>();
            _manager = new ExclusionManagementManager(_exclusionDal.Object, _exclusionManager.Object);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _exclusionDal = null;
            _manager = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Gets the restrictions success.
        /// </summary>
        [TestMethod]
        public void GetRestrictions_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetRestrictions()).Returns(new List<Restriction>() { new Entity.Restriction() { Id = IDENTITY_ONE, Active = true, Name = RESTRICTION_NAME, Description = RESTRICTION_NAME } });

            //Act
            List<Restriction> restrictions = _manager.GetRestrictions();

            //Assert
            Assert.AreNotEqual(null, restrictions);
            Assert.AreEqual(IDENTITY_ONE, restrictions.Count);
            Assert.AreEqual(RESTRICTION_NAME, restrictions[0].Name);
        }

        /// <summary>
        /// Gets the restriction throws system exception.
        /// </summary>
        [TestMethod]
        public void GetRestriction_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetRestrictions()).Throws(new Exception { });

            List<Restriction> restrictions = null;
            try
            {
                //Act
                restrictions = _manager.GetRestrictions();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, restrictions);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the properties success.
        /// </summary>
        [TestMethod]
        public void GetProperties_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetAllProperties(It.IsAny<bool?>())).Returns(new List<Property>() { new Property() { PropertyId = IDENTITY_ONE, IsSelected = true, PropertyName = PROPERTY_NAME } });

            //Act
            List<Property> properties = _manager.GetAllProperties(true);

            //Assert
            Assert.AreNotEqual(null, properties);
            Assert.AreEqual(IDENTITY_ONE, properties.Count);
            Assert.AreEqual(PROPERTY_NAME, properties[0].PropertyName);
        }

        /// <summary>
        /// Gets the properties throws system exception.
        /// </summary>
        [TestMethod]
        public void GetProperties_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetAllProperties(It.IsAny<bool?>())).Throws(new Exception { });

            List<Property> properties = null;
            try
            {
                //Act
                properties = _manager.GetAllProperties();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, properties);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the configurable exclusion success.
        /// </summary>
        [TestMethod]
        public void GetConfigurableExclusion_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>())).Returns(new List<ExclusionPlan>() { new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME, Active = true, Property = IDENTITY_ONE.ToString(), Restrictions = new List<Restriction>() { new Restriction() { Id = IDENTITY_ONE, Name = RESTRICTION_NAME, Description = RESTRICTION_NAME, Active = true } } } });
            _exclusionManager.Setup(x => x.GetConfiguredExclusionPlanName(It.IsAny<string>())).Returns(EXCLUSION_PLAN_NAME);
            //Act
            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(IDENTITY_ONE, true, true, string.Empty, 0);

            //Assert
            Assert.AreNotEqual(null, exclusionPlans);
            Assert.AreEqual(IDENTITY_ONE, exclusionPlans.Count);
            Assert.AreEqual(EXCLUSION_PLAN_NAME, exclusionPlans[0].ExclusionPlanName);
        }

        /// <summary>
        /// Gets the configurable exclusion throws system exception.
        /// </summary>
        [TestMethod]
        public void GetConfigurableExclusion_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetAllConfigurableExclusion(It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception { });

            List<ExclusionPlan> exclusionPlans = null;
            try
            {
                //Act
                exclusionPlans = _manager.GetAllConfigurableExclusion(IDENTITY_ONE, true, true, string.Empty, IDENTITY_ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, exclusionPlans);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the patron exclusions success.
        /// </summary>
        [TestMethod]
        public void GetPatronExclusions_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>())).Returns(new List<ExclusionPlan>() { new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME, Active = true, Property = IDENTITY_ONE.ToString(), Restrictions = new List<Restriction>() { new Restriction() { Id = IDENTITY_ONE, Name = RESTRICTION_NAME, Description = RESTRICTION_NAME, Active = true } } } });
            _exclusionManager.Setup(x => x.GetConfiguredExclusionPlanName(It.IsAny<string>())).Returns(EXCLUSION_PLAN_NAME);

            //Act
            List<ExclusionPlan> exclusionPlans = _manager.GetPatronExclusions(IDENTITY_ONE, DateTime.Now, string.Empty, null, true);

            //Assert
            Assert.AreNotEqual(null, exclusionPlans);
            Assert.AreEqual(IDENTITY_ONE, exclusionPlans.Count);
            Assert.AreEqual(EXCLUSION_PLAN_NAME, exclusionPlans[0].ExclusionPlanName);
        }

        /// <summary>
        /// Gets the patron exclusion throws system exception.
        /// </summary>
        [TestMethod]
        public void GetPatronExclusion_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.GetPatronExclusions(It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<bool>())).Throws(new Exception { });

            List<ExclusionPlan> exclusionPlans = null;
            try
            {
                //Act
                exclusionPlans = _manager.GetPatronExclusions(IDENTITY_ONE, DateTime.Now, string.Empty, null, true);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, exclusionPlans);
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Saves the configurable exclusion success.
        /// </summary>
        [TestMethod]
        public void SaveConfigurableExclusion_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.SaveConfigurableExclusion(It.IsAny<ExclusionPlan>())).Returns(1);

            //Act
            int output = _manager.SaveConfigurableExclusion(new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME });

            //Assert
            Assert.AreEqual(IDENTITY_ONE, output);
        }

        /// <summary>
        /// Saves the configurable exclusion throws system exception.
        /// </summary>
        [TestMethod]
        public void SaveConfigurableExclusion_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.SaveConfigurableExclusion(It.IsAny<ExclusionPlan>())).Throws(new Exception { });

            try
            {
                //Act
                _manager.SaveConfigurableExclusion(new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME });
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Assigns the exclusion to patron success.
        /// </summary>
        [TestMethod]
        public void AssignExclusionToPatron_Success()
        {
            //Arrange
            //long output;
            _exclusionDal.Setup(fake => fake.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Returns((1,""));

            //Act
            (long output,string propName) = _manager.AssignExclusionToPatron(new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, IDENTITY_ONE, DateTime.Now, DateTime.Now, false);

            //Assert
            Assert.AreEqual(IDENTITY_ONE, output);
        }

        /// <summary>
        /// Assigns the exclusion to patron throws system exception.
        /// </summary>
        [TestMethod]
        public void AssignExclusionToPatron_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.AssignExclusionToPatron(It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Throws(new Exception { });

            try
            {
                //Act
                _manager.AssignExclusionToPatron(new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, IDENTITY_ONE, DateTime.Now, DateTime.Now, false);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Assigns the exclusion to patrons success.
        /// </summary>
        [TestMethod]
        public void AssignExclusionToPatrons_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.AssignExclusionToPatrons(It.IsAny<DataTable>(), It.IsAny<ExclusionPlan>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<char>())).Returns(new DataTable());

            //Act
            DataTable output = _manager.AssignExclusionToPatrons(new DataTable(), new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, DateTime.Now, DateTime.Now, IDENTITY_ONE, string.Empty, IDENTITY_ONE, false, 'A');

            //Assert
            Assert.IsNotNull(output);
        }

        /// <summary>
        /// Assigns the exclusion to patrons throws system exception.
        /// </summary>
        [TestMethod]
        public void AssignExclusionToPatrons_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.AssignExclusionToPatrons(It.IsAny<DataTable>(), It.IsAny<ExclusionPlan>(), It.IsAny<DateTime>(), It.IsAny<DateTime?>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<char>())).Throws(new Exception { });

            try
            {
                //Act
                DataTable output = _manager.AssignExclusionToPatrons(new DataTable(), new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, DateTime.Now, DateTime.Now, IDENTITY_ONE, string.Empty, IDENTITY_ONE, false, 'A');
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the patron configured exclusion flag status success.
        /// </summary>
        [TestMethod]
        public void GetPatronConfiguredExclusionFlagStatus_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.usp_UC_PL_StatusCodeFlag_Get(It.IsAny<long>(), It.IsAny<DateTime>())).Returns(new List<PlayerExclusionFlagStatus>() { new PlayerExclusionFlagStatus { IsConfigurableExclusion = true } });

            //Act
            List<PlayerExclusionFlagStatus> exclusionPlanFlags = _manager.GetPatronExclusionsPlanStatus(IDENTITY_ONE, DateTime.Now);

            //Assert
            Assert.IsNotNull(exclusionPlanFlags);
            Assert.AreEqual(true, exclusionPlanFlags[0].IsConfigurableExclusion);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsLocalExclusion);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsUniversalExclusion);
        }

        /// <summary>
        /// Gets the patron prop86 flag status success.
        /// </summary>
        [TestMethod]
        public void GetPatronProp86FlagStatus_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.usp_UC_PL_StatusCodeFlag_Get(It.IsAny<long>(), It.IsAny<DateTime>())).Returns(new List<PlayerExclusionFlagStatus>() { new PlayerExclusionFlagStatus { IsLocalExclusion = true } });

            //Act
            List<PlayerExclusionFlagStatus> exclusionPlanFlags = _manager.GetPatronExclusionsPlanStatus(IDENTITY_ONE, DateTime.Now);

            //Assert
            Assert.IsNotNull(exclusionPlanFlags);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsConfigurableExclusion);
            Assert.AreEqual(true, exclusionPlanFlags[0].IsLocalExclusion);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsUniversalExclusion);
        }

        /// <summary>
        /// Gets the patron universal exclusion flag status success.
        /// </summary>
        [TestMethod]
        public void GetPatronUniversalExclusionFlagStatus_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.usp_UC_PL_StatusCodeFlag_Get(It.IsAny<long>(), It.IsAny<DateTime>())).Returns(new List<PlayerExclusionFlagStatus>() { new PlayerExclusionFlagStatus { IsUniversalExclusion = true } });

            //Act
            List<PlayerExclusionFlagStatus> exclusionPlanFlags = _manager.GetPatronExclusionsPlanStatus(IDENTITY_ONE, DateTime.Now);

            //Assert
            Assert.IsNotNull(exclusionPlanFlags);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsConfigurableExclusion);
            Assert.AreEqual(false, exclusionPlanFlags[0].IsLocalExclusion);
            Assert.AreEqual(true, exclusionPlanFlags[0].IsUniversalExclusion);
        }

        /// <summary>
        /// Removes the exclusion from patrons success.
        /// </summary>
        [TestMethod]
        public void RemoveExclusionFromPatrons_Success()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.RemoveExclusionFromPatrons(It.IsAny<DataTable>(), It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<DateTime>())).Returns(new DataTable());

            //Act
            DataTable output = _manager.RemoveExclusionFromPatrons(new DataTable(), new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, IDENTITY_ONE, string.Empty, IDENTITY_ONE, false, string.Empty, string.Empty, 'D', DateTime.Now);

            //Assert
            Assert.IsNotNull(output);
        }

        /// <summary>
        /// Removes the exclusion from patrons throws system exception.
        /// </summary>
        [TestMethod]
        public void RemoveExclusionFromPatrons_Throws_SystemException()
        {
            //Arrange
            _exclusionDal.Setup(fake => fake.RemoveExclusionFromPatrons(It.IsAny<DataTable>(), It.IsAny<ExclusionPlan>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<DateTime>())).Throws(new Exception { });

            try
            {
                //Act
                DataTable output = _manager.RemoveExclusionFromPatrons(new DataTable(), new ExclusionPlan() { ExclusionPlanId = IDENTITY_ONE, ExclusionPlanName = EXCLUSION_PLAN_NAME }, IDENTITY_ONE, string.Empty, IDENTITY_ONE, false, string.Empty, string.Empty, 'D', DateTime.Now);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_NAME, ex.GetType().ToString());
            }
        }
        #endregion
    }
}
