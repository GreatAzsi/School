using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace School
{
    internal class Student
    {
        public string name { get; set; }
        public int birthYear { get; set; }
        public string gender { get; set; }


        public Student(string[] data)
        {
            if (data.Length == 3)
            {
                this.name = data[0];
                this.birthYear = int.Parse(data[1].Trim('.'));
                this.gender = data[2];
            }
        }
        public Student(string type, int birthYear, string gender)
        {
            this.name = type;
            this.birthYear = birthYear;
            this.gender = gender;
        }
        public override string ToString()
        {
            return $"Type: {name}, Birth Year: {birthYear}, Gender: {gender}";
        }

    }
}