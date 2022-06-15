using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SideCar.Client.UnitTest.ViewModel
{
    [TestClass]
    public class TheoEarningsCalcVMTest
    {
        #region Test variables
        TheoEarningsCalcVM _theoEarningsCalcVM;
        #endregion

        #region Test Methods
        /// <summary>
        /// Executes the theo earnings calculate when theoretical earnings list is empty.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_WhenTheoreticalEarningsListIsEmpty()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual(Visibility.Collapsed, _theoEarningsCalcVM.BtnCreditEarningVisible);
            Assert.AreEqual(Visibility.Collapsed, _theoEarningsCalcVM.LblExceedLimitVisible);
        }

        /// <summary>
        /// Executes the theo earnings calculate with spend category.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_WithSpendCategory()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            lstEarning.Add(new TheoreticalEarnings { SpendCategoryID = 1, SpendCategoryName = "test" });
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual("test", _theoEarningsCalcVM.SpendCategories[0].SpendCategoryName);
            Assert.AreEqual(1, _theoEarningsCalcVM.SpendCategories[0].SpendCategoryID);
        }

        /// <summary>
        /// Executes the theo earnings calculate when throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_When_Throws_Exception()
        {
            _theoEarningsCalcVM = null;
            List<TheoreticalEarnings> lstEarning = null;
            try
            {
                _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            }
            catch (Exception)
            {
                Assert.IsNull(_theoEarningsCalcVM);
            }
        }

        /// <summary>
        /// Executes the theo earnings calculate with bucket information.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_With_BucketInformation()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            lstEarning.Add(new TheoreticalEarnings { SpendCategoryID = 1, SpendCategoryName = "test", BucketTypeID = 1, BucketTypeName = "Test Bucket" });
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual("Test Bucket", _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].BucketTypeName);
            Assert.AreEqual(1, _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].BucketTypeID);
        }

        /// <summary>
        /// Executes the theo earnings calculate with ratio i ds.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_With_RatioIDs()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            lstEarning.Add(new TheoreticalEarnings { SpendCategoryID = 1, SpendCategoryName = "test", Ratio = 1, SpendCategoryRatioID = 3 });
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual(3, _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].SpendCategoryRatioID);
            Assert.AreEqual(1, _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].Ratio);
        }

        /// <summary>
        /// Executes the theo earnings calculate with precision rounding presentation.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_With_Precision_Rounding_Presentation()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            lstEarning.Add(new TheoreticalEarnings { SpendCategoryID = 1, SpendCategoryName = "test", Precision = 10, Rounding = "20", Presentation = "30" });
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual("20", _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].Rounding);
            Assert.AreEqual("30", _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].Presentation);
            Assert.AreEqual(10, _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].Precision);
        }

        /// <summary>
        /// Executes the theo earnings calculate w ith adjustment limit.
        /// </summary>
        [TestMethod]
        public void Execute_TheoEarningsCalc_WIth_AdjustmentLimit()
        {
            List<TheoreticalEarnings> lstEarning = new List<TheoreticalEarnings>();
            lstEarning.Add(new TheoreticalEarnings { SpendCategoryID = 1, SpendCategoryName = "test", AdjustmentLimit = 1000 });
            _theoEarningsCalcVM = new TheoEarningsCalcVM(lstEarning);
            Assert.AreEqual(1000, _theoEarningsCalcVM.SpendCategories[0].EarningCategory[0].AdjustmentLimit);
        }
        #endregion
    }
}
