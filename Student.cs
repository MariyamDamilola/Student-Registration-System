namespace StudentRegistrationSYSTEM;

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Course { get; set; }
    public string StudentId { get; private set; }
    public DateTime CreatedAt { get; set; }

    public void GenerateStudentId()
    {
        Random rnd = new Random();
        string number  = rnd.Next(1000, 9999).ToString();
        StudentId = $"STD/{number}";
    }

    public void SetcreatedAt()
    {
        CreatedAt = DateTime.Now;
    }

    public void DisplayStudentInfo()
    {
        Console.WriteLine($"\nName: {Name} \n Age: {Age} \n  Course: {Course} \n StudentId: {StudentId} \n Registered: {CreatedAt}");
    }
    
}