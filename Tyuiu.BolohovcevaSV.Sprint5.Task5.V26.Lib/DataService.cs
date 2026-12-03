using System;
using System.IO;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.BolohovcevaSV.Sprint5.Task5.V26.Lib
{
    public class DataService : ISprint5Task5V26
    {
        public double LoadFromDataFile(string path)
        {
            double sumPlus = 0;
            double sumMinus = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] nums = line.Split(' ');

                    for (int i = 0; i < nums.Length; i++)
                    {
                        double num = Convert.ToDouble(nums[i], CultureInfo.InvariantCulture);

                        if (num > 0)
                        {
                            sumPlus += num;
                        }
                        else if (num < 0)
                        {
                            sumMinus += num;
                        }
                    }

                }
            }
            return Math.Round(sumPlus -  sumMinus, 3);
        }
    }
}
