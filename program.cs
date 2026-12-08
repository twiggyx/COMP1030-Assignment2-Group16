using System.Text;
public class Program{


static List<Student> students = new List<Student>();
static List<Course> courses = new List<Course>();


static void Main(string[] args)
{
//---------------------------------------------------------------------------------------------------//
//Main Menu Section

//Creating a loop to keep the program running until the user chooses to exit
    while (true)
    {
        //building the main menu for the student registration system
        Console.WriteLine("Welcome to the Student Registration System");
        Console.WriteLine("1. Register Student");
        Console.WriteLine("2. Add Course");
        Console.WriteLine("3. Enroll Student in Course");
        Console.WriteLine("4. Display All Students");
        Console.WriteLine("5. Display All Courses");
        Console.WriteLine("6. Generate Student Report");
        Console.WriteLine("7. Exit");
        Console.Write("Enter Your Choice: ");

        string choice = Console.ReadLine();
        int selection;
        //checking for valid integer input
        if (!int.TryParse(choice, out selection))
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 7.");
            continue;
        }
        //switch statement to handle the menu selection
        switch (selection)
        {
            case 1:
                RegisterStudent();
                break;
            case 2:
                AddCourse();
                break;
            case 3:
                CourseEnrollment();
                break;
            case 4:
                DisplayAllStudents();
                break;
            case 5:
                DisplayAllCourses();
                break;
            case 6:
                GenerateStudentReport();
                break;
            case 7:
            Console.WriteLine("Thank You For Using the Student Registration System. Goodbye!");
                return;
            default:
            //Error message if input wasnt between 1-7
                Console.WriteLine("Invalid option. Please select a number between 1 and 7.");
                break;
        }
    }
}

static void RegisterStudent()
{



    Console.Write("Enter Student ID:");
    int id;

    if (!int.TryParse(Console.ReadLine(), out id))
    {
        Console.WriteLine("Invalid Student ID. Please give a valid ID.");
        return;
    }

    foreach (Student student in students)
    {
        if (student.StudentID == id)
        {
            Console.WriteLine("Student ID already exists.");
            return;
        }
    }

    Console.Write("Enter Student Name:");
    string name = Console.ReadLine();

    Console.Write("Enter Email:");
    string email = Console.ReadLine();

    Console.Write("Enter Program:");
    string program = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name) ||
        string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(program))
    {
        Console.WriteLine("Please give all student information");
        return;
    }

    Student newStudent = new Student(id, name, email, program);

    students.Add(newStudent);

    Console.WriteLine("Student registration successfull");
}



static void AddCourse()
{
    Console.Write("Enter Course Code:");
    string code = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(code))
    {
        Console.WriteLine("Course code cant be empty.");
        return;
    }

    foreach (Course course in courses)
    {
        if (course.CourseCode == code)
        {
            Console.WriteLine("Course code already exists");
            return;
        }
    }

    Console.Write("Enter Course Name:");
    string name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Course name cant be empty.");
        return;
    }

    Console.Write("Enter Credits (1-6): ");
    int credits;

    if (!int.TryParse(Console.ReadLine(), out credits))
    {
        Console.WriteLine("Please enter a valid number.");
        return;
    }

    if (credits < 1 || credits > 6)
    {
        Console.WriteLine("Credits must be between 1 and 6.");
        return;
    }

    Course newCourse = new Course(code, name, credits);

    courses.Add(newCourse);

    Console.WriteLine("Course registration successfull");
}
//---------------------------------------------------------------------------------------------------//
//Course Enrollment Section
static void CourseEnrollment()
    {
        Console.WriteLine("Enter Student ID:");
//-------------------------------------------------------------------------------------------------//
//Student ID Checking
        int id;
    
        //checking for valid integer input of student ID
        if (!int.TryParse(Console.ReadLine(), out id))
        {
        //displaying error message for invalid inoput
        Console.WriteLine("Invalid Student ID. Please give a valid ID.");
        return;
        }
        //declaring student variable to hold the id being searched for
        Student foundStudent = null;
        //searching student id list for matching id entered
        foreach (Student student in students)
        {
        if (student.StudentID == id)
        {
            //assigning the found student to the variable, breaking loop to avoid unnecessary iterations
            foundStudent = student;
            break;
        }
        }
        if (foundStudent == null){
        Console.WriteLine("Student not found, please register the student first.");
        return;
     }

        Console.WriteLine("Student found: " + foundStudent.StudentName);
        Console.WriteLine("Enter Course Code to enroll in:");
    //---------------------------------------------------------------------------------------------------------------------------//
    //Course Code Checking and Enrollment
        string code = Console.ReadLine();

        //checking for empty course code input
        if (string.IsNullOrWhiteSpace(code))
        {
            Console.WriteLine("Course code cant be empty.");
            return;
        }

        //declaring course variable to hold the course being searched for
        Course foundCourse = null;
        //searching course code list
        foreach (Course course in courses)
        {
            //Checking if the course code matches courses lists codes
        if (course.CourseCode == code)
        {
            //assigning found course code to variable and stopping the search loop
            foundCourse = course;
            break;
        }
        }
        if (foundCourse == null)
        {
            //displaying error message if course code is not found in the list
            Console.WriteLine("Course not found, please register the course first.");
            return;
        }
    
        //enrolling student in course if course code matches
        foundStudent.EnrollInCourse(foundCourse.CourseCode);
        Console.WriteLine($"Student enrolled in {foundCourse.CourseCode} successfully.");
        }

//---------------------------------------------------------------------------------------------------//
//Display All Students Information Section
    static void DisplayAllStudents()
    {
        Console.WriteLine("List of Registered Students:");
        //loop through the students list
        foreach (Student student in students)
        {
            //displaying each students info
            student.DisplayStudentInfo();
            Console.WriteLine("------------------");
        }
        //if there are no students in list, displaying error
        if (students.Count == 0)
        {
            Console.WriteLine("No students registered in the system.");
            return;
        }
    }

    //---------------------------------------------------------------------------------------------------//
    //Display All Courses Section
    static void DisplayAllCourses()
    {
        Console.WriteLine("List of Registered Courses:");
        //loop through the courses list
        foreach (Course course in courses)
        {
            //displaying each courses info
            course.DisplayCourseInfo();
            Console.WriteLine("------------------");
        }
        //if there are no courses in list, displaying error
        if (courses.Count == 0)
        {
            Console.WriteLine("No courses registered in the system.");
            return;
        }
    }

    //---------------------------------------------------------------------------------------------------//
    //Student Registration Report Generation Section
    static void GenerateStudentReport()
    {
        //Creating new stringbuilder object to hold the report data
        StringBuilder reportBuilder = new StringBuilder();
        //default title
        reportBuilder.AppendLine("===========================");
        reportBuilder.AppendLine("Student Registration Report");
        reportBuilder.AppendLine("===========================");
        //looping through each student in list
        foreach (Student student in students)
        {
            //Building personalized student report
            reportBuilder.AppendLine($"Student ID: {student.StudentID}");
            reportBuilder.AppendLine($"Student Name: {student.StudentName}");
            reportBuilder.AppendLine($"Email: {student.Email}");
            reportBuilder.AppendLine($"Program: {student.ProgramName}");
            reportBuilder.AppendLine();
            reportBuilder.AppendLine("Registered Courses:");
            reportBuilder.AppendLine(string.Join(", ", student.RegisteredCourses));
            reportBuilder.AppendLine("------------------");
            //Displaying Report to Screen
            Console.WriteLine(reportBuilder.ToString());
        }
        reportBuilder.AppendLine("===========================");
        //If there are no students in the system display an error message
        if (students.Count == 0)
        {
            Console.WriteLine("No students registered in the system.");
            return;
        }
    }
}
    




    
