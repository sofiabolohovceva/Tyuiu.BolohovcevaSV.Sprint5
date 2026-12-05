using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint5.Task7.V15.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckLoadDataAndSave()
        {
            string path = Path.Combine(@"C:\DataSprint5", "OutPutDataFileTask7V15.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
