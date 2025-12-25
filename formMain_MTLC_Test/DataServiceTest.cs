using Microsoft.VisualStudio.TestTools.UnitTesting;
using formMain_MTLC_Lib;
using System;

namespace formMain_MTLC_Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void LoadCsv_FileExists_ReturnsDataTable()
        {
            DataService ds = new DataService();

            string path = @"C:\samueltenkeu-rgb\Tyuiu.TenkeumiaffoSL.Sprint7\files\csv\Cars.csv";

            string[] columns =
            {
                "Номер", "Марка", "Состояние", "Местоположение",
                "СрСкорость", "Грузоподъёмность", "Расход"
            };

            var table = ds.LoadCsv(path, columns);

            Assert.IsTrue(table.Rows.Count > 0);
        }
    }
}
