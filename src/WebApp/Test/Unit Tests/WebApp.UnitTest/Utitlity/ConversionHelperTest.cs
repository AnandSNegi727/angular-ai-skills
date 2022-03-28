using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Utitlity;
using System.Data;
using ATI.Loyalty.Common.Shared.Utilities;

namespace WebApp.UnitTest.Utitlity
{
    [TestClass]
    public class ConversionHelperTest
    {
        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
        }
        #endregion

        #region Test Methods

        [TestMethod]
        public void GetToDataSetTest()
        {
            //Arrange
            var result = ConversionHelper.ToDataSet(new List<char> { 'F'});
            Assert.IsNotNull(result);
            Assert.AreEqual(typeof(System.Data.DataSet),result.GetType());
        }

        [TestMethod]
        public void GetToDataTableTest()
        {
            //Arrange
            var result = ConversionHelper.ToDataTable(new List<char> { 'F' });
            Assert.IsNotNull(result);
            Assert.AreEqual(typeof(System.Data.DataTable), result.GetType());
        }

        [TestMethod]
        public void GetDataFromDataTableTest()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Drug", typeof(char));

            // Step 3: here we add rows.
            table.Rows.Add("A");

            var result = ConversionHelper.ConvertDataTableToList<char>(table);
            Assert.IsNotNull(result);
            Assert.AreEqual(typeof(List<System.Char>), result.GetType());
        }

        #endregion Test Methods
    }
}
