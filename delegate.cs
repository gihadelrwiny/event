namespace ConsoleApp11
{


    
    internal class Program
    {
       
        static void Main(string[] args)
        {

            department department = new department();
            student student = new student() { name="ahmed",id=3};
            student student2 = new student() { name = "Mohamed", id = 4 };
            student2.Absentday = 6;
            student.Absentday = 4;
            department.add(student2);
          
            department.add(student);
          
            department.DisplayStudents();
        }
    }

}