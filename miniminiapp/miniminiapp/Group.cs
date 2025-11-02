using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniminiapp
{
    internal class Group
    {
        private static int _No  = 100;
                public string No { get;  }
        public Student[] _students = new Student[0];
        public Group(string no)
        {
            _No++;
            No =$"AP{_No}";
        }
        public void AddStudent(Student student)
        {
            Array.Resize(ref _students, _students.Length + 1);
            _students[_students.Length - 1] = student;
        }
       public void GetAllStudents()
        {
            foreach (var student in _students)
            {
                Console.WriteLine(student.ShowInfo());
            }
        }

       public Student[] Sort ()
        {
            
            Array.Sort(_students, (s1, s2) => s2.Point.CompareTo(s1.Point));
            

            return _students;

        }
    }
}
