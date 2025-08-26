using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class department
    {
      private  List<student> stud=new List<student>();
        public void add(student student)
        {
            stud.Add(student);
            student.studentfire += remove;
        }

        public void remove(object studen, EventArgs e)
        {
            stud.Remove(studen as student);
        }
        public void DisplayStudents()
        {
            Console.WriteLine("Students in department:");

            foreach (var student in stud)
            {
                Console.WriteLine(
                    $"ID: {student.id}, " +
                    $"Name: {student.name}, " +
                    $"Absences: {student.Absentday}"
                );
            }
        }

    }
}
