using System;
using System.Collections.Generic;
using System.Text;

namespace exercises2.Student_Class
{
    public class Student
    {
        public string Name { get; set; }
        public int Id { get; set; }

        private List<double> listOfgrades = new List<double>();

        public void AddGrade(double grade)
        {
            listOfgrades.Add(grade);
        }

        public double CalculateAverageGrade()
        {
            if (listOfgrades.Count() == 0)
                return 0;

            return listOfgrades.Sum() / listOfgrades.Count();
        }
    }
}
