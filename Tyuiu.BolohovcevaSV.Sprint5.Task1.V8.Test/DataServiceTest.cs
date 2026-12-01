using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task1.V8.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task1.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);

            string[] lines = File.ReadAllLines(path);

            double[] wait =
            {
                13.81, 11.87, 9.87, 7.74, 5.36,
                2.50, 0.00, 0.79, -1.75, -3.78, -5.71
            };

            Assert.AreEqual(wait.Length, lines.Length);

            for (int i = 0; i < wait.Length; i++)
            {
                double res = Convert.ToDouble(lines[i]);
                Assert.AreEqual(wait[i], res, 0.01);
            }
        }
    }
}