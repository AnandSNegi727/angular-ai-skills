using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.Common.Utiliy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HA.HALo.Common.Utiliy.Data.Tests
{
    [TestClass()]
    public class ChecksumUtilHelperTests
    {
        [TestMethod()]
        public void CreateCheckSumTest()
        {
            long bucketId = 1;
            long propertyGroupId = 1;
            long playerId = 1;
            long tick = DateTime.Now.Ticks;
            long salt = DateTime.Now.Ticks;
            decimal bal = 100;

            byte[] checksum1 = ChecksumUtilHelper.CreateCheckSum(bucketId, propertyGroupId, playerId, tick, salt, bal);
            byte[] checksum2 = ChecksumUtilHelper.CreateCheckSum(bucketId, propertyGroupId, playerId, tick, salt, bal);

            long checksum1Long = BitConverter.ToInt64(checksum1, 0);
            long checksum2Long = BitConverter.ToInt64(checksum2, 0);

            Assert.IsTrue(checksum1Long == checksum2Long);
        }

        [TestMethod()]
        public void IsValidChecksumTest()
        {
            long bucketId = 1;
            long propertyGroupId = 1;
            long playerId = 1;
            long tick = DateTime.Now.Ticks;
            long salt = DateTime.Now.Ticks;
            decimal bal = 100;

            byte[] checksum1 = ChecksumUtilHelper.CreateCheckSum(bucketId, propertyGroupId, playerId, tick, salt, bal);

            Assert.IsTrue(ChecksumUtilHelper.IsValidChecksum(bucketId, propertyGroupId, playerId, tick, salt, bal, checksum1));
        }
    }
}