using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task4.V4.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task4.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadFromDataFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask4.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);

        }
    }
}
