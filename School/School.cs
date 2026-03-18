using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace School
{
    internal class School
    {
        public List<Student> students { get; set; }


        public School(List<Student> student = null)
        {
            students = student;
            /*if(student == null)
            {
                student = new List<Student>();
            }*/
        }
        public School()
        {
            students = new List<Student>();
        }
        public bool FireStudent(string name)
        {
            bool temp = false;
            foreach(Student item in students)
            {
                if(item.name == name)
                {
                    students.Remove(item);
                    return true;
                }  
           
            }
            return false;
        }
        
        public void HireStudent(int index, string name, int birthYear, string gender)
        {
            students.Insert(index, new Student(name, birthYear, gender));
        }
        public void HireStudent(string name, int birthYear, string gender)
        {
            students.Add(new Student(name, birthYear, gender));
        }
        public int CountStudents()
        {
            return students.Count();
        }
       
    }
}