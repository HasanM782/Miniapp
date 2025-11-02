using System;

namespace miniminiapp
{
    internal class Student
    {
        private static int _idCounter = 0;
        public int Id { get; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public double Point { get; set; }

        public Student(string name, string surname, double point)
        {
            _idCounter++;
            Id = _idCounter;
            Name = name;
            Surname = surname;
            Point = point;
        }

        public string ShowInfo()
        {
            return $"Id: {Id}, Name: {Name}, Surname: {Surname}, Age: {Age}, Point: {Point}";
        }

        public static bool operator >(Student s1, Student s2) => s1.Point > s2.Point;
        public static bool operator <(Student s1, Student s2) => s1.Point < s2.Point;
    }
}
