using miniminiapp;
using System;

Student student1 = new Student("John", "Doe", 85.5);
Student student2 = new Student("Jane", "Smith", 92.0);
Student student3 = new Student("Alice", "Johnson", 78.0);
Student student4 = new Student("Bob", "Brown", 88.5);


Group group1 = new Group("1");
group1.AddStudent(student1);
group1.AddStudent(student2);
group1.AddStudent(student3);
group1.AddStudent(student4);

Console.WriteLine($"Group No: {group1.No}");
Console.WriteLine("-----All Students-----");
group1.GetAllStudents();

Console.WriteLine("-----Sorted Students by Point-----");
Student[] sortedStudents = group1.Sort();
foreach (var student in sortedStudents)
{
    Console.WriteLine(student.ShowInfo());
}

Group group2 = new Group("2");
Console.WriteLine($"Second Group No: {group2.No}");
