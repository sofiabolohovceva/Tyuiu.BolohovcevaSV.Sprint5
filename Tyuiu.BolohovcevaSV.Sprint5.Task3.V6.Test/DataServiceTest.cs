using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task3.V6.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task3.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveToFileTextData()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
