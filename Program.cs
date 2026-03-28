// See https://aka.ms/new-console-template for more information


using StudentRegistrationSYSTEM;

var studentList = new List<Student>();
bool running = true;


while (running)
{
    Console.WriteLine("\n ======> MENU <======");
    Console.WriteLine("1. Register Student");
    Console.WriteLine("2. Admin Login");
    Console.WriteLine("3. Exit");

    Console.WriteLine("Select an option: ");
    string input = Console.ReadLine();


    switch (input)
    {
        case "1":
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($" ===> Register Student {i} of 3 ---");
                Student newStudent = new Student();
                Console.Write("Enter Name: ");
                newStudent.Name = Console.ReadLine();
                Console.Write("Enter Age: ");
                newStudent.Age = int.Parse(Console.ReadLine());
                Console.Write("Enter Course: ");
                newStudent.Course =  Console.ReadLine();
                newStudent.GenerateStudentId();
                newStudent.SetcreatedAt();
                
                Console.WriteLine($"Successfully registered student! \n Name: {newStudent.Name} \n Assigned ID: {newStudent.StudentId}");
            }
            break;
        case "2":
            Console.WriteLine("\n ====> ADMIN MENU <====");
            Console.WriteLine("1. Find Student by StudentId");
            Console.WriteLine("2. Display All Students");
            Console.WriteLine("Back to Main Menu");
            
            Console.WriteLine("Select Admin Option: ");
            string adminChoice = Console.ReadLine();

            if (adminChoice == "1")
            {
                Console.Write("Enter student ID: ");
                string searchId = Console.ReadLine();
                Student found = studentList.Find(s => s.StudentId == searchId);

                if (found != null) {found.DisplayStudentInfo();}
                else
                {
                    Console.Write("Student not found!");
                }
            }
            else if (adminChoice == "2")
            {
               Console.WriteLine(" \n ==== All Registered Students <====");
               foreach (var student in studentList)
               {
                   student.DisplayStudentInfo();
               }
            }
            break;
        case "3":
            Console.WriteLine("Exiting Program....");
            running = false;
            break;
        default:
            Console.WriteLine("Invalid Input. Please try again.");
            break;

    }
}