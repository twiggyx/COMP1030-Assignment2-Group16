using System;
using System.Collections.Generic;

public class Student
{
    private int studentID;
    private string studentName;
    private string email;
    private string programName;

    public List<string> RegisteredCourses = new List<string>();

    public int StudentID
    {
        get { return studentID; }
        set { studentID = value; }
    }

    public string StudentName
    {
        get { return studentName; }
        set { studentName = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public string ProgramName
    {
        get { return programName; }
        set { programName = value; }
    }

    public Student(int id, string name, string studentEmail, string program)
    {
        studentID = id;
        studentName = name;
        email = studentEmail;
        programName = program;
    }
    public void DisplayStudentInfo()
    {
        Console.WriteLine("Student ID: " + studentID);
        Console.WriteLine("Student Name: " + studentName);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Program: " + programName);
        Console.WriteLine("Registered Courses: " + string.Join(", ", RegisteredCourses));
    }

    public void EnrollInCourse(string courseCode)
    {
        RegisteredCourses.Add(courseCode);
    }
}