namespace task4
{
    class Program
    {
        static Doctor currentDoctor = null;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nSelect mode:");
                Console.WriteLine("1 - Doctor");
                Console.WriteLine("2 - Student");
                Console.WriteLine("0 - Exit");
                Console.Write("Choice: ");
                string mode = Console.ReadLine();

                if (mode == "1")
                {
                    Console.Write("Enter doctor name: ");
                    string docName = Console.ReadLine() ?? "Doctor";
                    currentDoctor = new Doctor(docName);
                    currentDoctor.CreateExam();
                }
                else if (mode == "2")
                {
                    if (currentDoctor == null || currentDoctor.Exam == null)
                    {
                        Console.WriteLine("No exam available. Doctor must create one first.");
                        continue;
                    }

                    Console.Write("Enter student name: ");
                    string stuName = Console.ReadLine() ?? "Student";
                    var student = new Student(stuName);
                    student.TakeExam(currentDoctor.Exam);
                }
                else if (mode == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }

            Console.WriteLine("\nProgram ended.");
        }
    }
}


















