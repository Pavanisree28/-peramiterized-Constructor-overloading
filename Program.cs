using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Constructor_overloading
{
    class student
    {
        int id;
        string name;
        string course;
        string college;

        public student()
        {
            id = 1;
            name = "Ram";
            course = "B.Tech";
            college = "NIT";

        }
        public student (int Id, string Name,string Course,string College)
        {
                       id = Id;
            name = Name;
            course = Course;
            college = College;
        }
        public student(int Id, string Name, string Course)
        {
            id = Id;
            name = Name;
            course = "MECHANICAL";
            college = "Not Provide";
        }
        public student (int Id, string Name)
        {
            id = Id;
            name = Name;
            course = "NOT POVIDE";
            college = "Not Provide";
        }
        
        public void display()
        {
            Console.WriteLine("Id: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Course: " + course);
            Console.WriteLine("College: " + college);
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student student = new student();
            student.display();
            student std = new student(101, "Ram", "Mehanical");
            std.display();
            student stu = new student(102, "Sita");
            stu.display();
        }
    }
}
