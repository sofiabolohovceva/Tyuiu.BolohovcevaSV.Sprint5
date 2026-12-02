using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task4.V4.Lib
{
    public class DataService : ISprint5Task4V4
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path);
            double y = Convert.ToDouble(strX, CultureInfo.InvariantCulture);
            double res = ((0.25 * y) / Math.Cos(y));
            res = Math.Round(res, 3);

            return res;
        }
    }
}
