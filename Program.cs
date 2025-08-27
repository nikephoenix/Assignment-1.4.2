// See https://aka.ms/new-console-template for more information


// Write a class: "Student" with properties: StudentId(int), StudentFirstName(string), StudentLastName(string), StudentGrade(char)
// Instantiate the class and assign data to properties. Display the data back on console.

class Student
{
    public int StudentId { get; set; }
    public string StudentFirstName { get; set; }
    public string StudentLastName { get; set; }
    public char StudentGrade { get; set; }
}

class Program
{
     static void Main(string[] args)
    {
        Student student = new Student();
        student.StudentId = 1267;
        student.StudentFirstName = "Harry";
        student.StudentLastName = "Bingham";
        student.StudentGrade = 'A';
        Console.WriteLine("Student ID: " + student.StudentId);
        Console.WriteLine("Student First Name: " + student.StudentFirstName);
        Console.WriteLine("Student Last Name: " + student.StudentLastName);
        Console.WriteLine("Student Grade: " + student.StudentGrade);
    }
}

