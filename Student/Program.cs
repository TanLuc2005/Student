using System;

class Student
{
    // Static field + property to track total students
    private static int totalStudents = 0;
    public static int TotalStudents
    {
        get { return totalStudents; }
    }

    // Properties
    public int StudentID { get; private set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }   // Nullable
    public DateTime EnrollmentDate { get; set; } // Default = now

    // Default constructor
    public Student()
    {
        totalStudents++;
        StudentID = totalStudents;

        FirstName = "Unknown";
        LastName = "Unknown";
        DateOfBirth = null;
        EnrollmentDate = DateTime.Now;
    }

    // Parameterized constructor
    public Student(string firstName, string lastName, DateTime? dob)
    {
        totalStudents++;
        StudentID = totalStudents;

        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dob;
        EnrollmentDate = DateTime.Now;
    }

    // Method to display student info
    public void DisplayInfo()
    {
        Console.WriteLine($"Student ID: {StudentID}");
        Console.WriteLine($"Name: {FirstName} {LastName}");
        Console.WriteLine($"Date of Birth: {DateOfBirth?.ToShortDateString() ?? "N/A"}");
        Console.WriteLine($"Enrollment Date: {EnrollmentDate.ToShortDateString()}");
        Console.WriteLine("-----------------------------------");
    }

    // Main method to test
    static void Main()
    {
        // Create students with different constructors
        Student s1 = new Student(); // default constructor
        s1.FirstName = "Alice";
        s1.LastName = "Nguyen";

        Student s2 = new Student("Bob", "Tran", new DateTime(2000, 5, 15));
        Student s3 = new Student("Charlie", "Le", null);
        Student s4 = new Student("David", "Pham", new DateTime(1999, 12, 1));

        // Display all students
        s1.DisplayInfo();
        s2.DisplayInfo();
        s3.DisplayInfo();
        s4.DisplayInfo();

        // Show total number of students
        Console.WriteLine("Total Students Created: " + Student.TotalStudents);

        Console.ReadLine(); // keep console open
    }
}
