using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankDb_lopanova;
using System.Collections.Generic;
using System;

namespace BankDbTests_lopanova
{
    [TestClass]
    public class UnitTest1_lopanova
    {

        public TestContext TestContext { get; set; }

        // DataRow
        [TestMethod]
        [DataRow(1, 1, 2)]
        [DataRow(2, 2, 4)]
        [DataRow(3, 3, 6)]
        [DataRow(0, 0, 0)] // Исправленный
        public void AddIntegers_FromDataRow_lopanova(int x, int y, int expected)
        {
            var target = new Maths_lopanova();
            int actual = target.AddIntegers(x, y);
            Assert.AreEqual(expected, actual, $"x:<{x}> y:<{y}>");
        }

        // DynamicData
        public static IEnumerable<object[]> AdditionData_lopanova
        {
            get
            {
                return new[]
                {
                    new object[] { 1, 1, 2 },
                    new object[] { 2, 2, 4 },
                    new object[] { 3, 3, 6 },
                    new object[] { 0, 0, 0 } // Исправленный
                };
            }
        }

        [TestMethod]
        [DynamicData(nameof(AdditionData_lopanova))]
        public void AddIntegers_FromDynamicData_lopanova(int x, int y, int expected)
        {
            var target = new Maths_lopanova();
            int actual = target.AddIntegers(x, y);
            Assert.AreEqual(expected, actual, $"x:<{x}> y:<{y}>");
        }

        // DataSource
        [TestMethod]
        [DataSource(
            "Microsoft.VisualStudio.TestTools.DataSource.CSV",
            "|DataDirectory|\\TestData_lopanova.csv",
            "TestData_lopanova#csv",
            DataAccessMethod.Sequential)]
        public void AddIntegers_FromCsv_lopanova()
        {
            var target = new Maths_lopanova();
            int x = Convert.ToInt32(TestContext.DataRow["FirstNumber"]);
            int y = Convert.ToInt32(TestContext.DataRow["SecondNumber"]);
            int expected = Convert.ToInt32(TestContext.DataRow["Sum"]);
            int actual = target.AddIntegers(x, y);
            Assert.AreEqual(expected, actual, $"x:<{x}> y:<{y}>");
        }
    }
}