using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task2.V15.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists); 
        }
    }
}
