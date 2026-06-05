string? Region = null;
Console.WriteLine($"Region (conditional): {Region?.ToUpper()}");
String displayRegion = Region ?? "Unassinged";
Console.WriteLine($"region (coalsced): {displayRegion}");
Region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {Region}");
string studentName="Abebe";
string studentId= "STU-001";
int EnrollmentCount=3;
decimal grantAmount=1999.99m;
DateTime enrolledAt= DateTime.UtcNow;
string campusRegion="null";

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {EnrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");
double grantPerStudent = 1999.99;
double totalAllocation = grantPerStudent * 100_000;

Console.WriteLine($"Total allocation decimal: {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

var corrected=enrollment with { CourseCode = "CS-402" };
Console.WriteLine(corrected);
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data?{enrollment == duplicate}");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

var s = new Student { Id = "S2", Name = "test", Age = 20, GPA = 3.0m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");


try
{
    s.Age = 5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Grade Report Section
Console.WriteLine("\n=== Grade Report ===");

var quiz = new Quiz 
{ 
    Title = "C# Basics Quiz", 
    CorrectAnswers = 8, 
    TotalQuestions = 10 
};

var lab = new LabAssignment 
{ 
    Title = "Console App Lab", 
    FunctionalityScore = 85m, 
    CodeQualityScore = 90m 
};

Console.WriteLine($"{quiz.Title}: {quiz.CalculateGrade():F2}%");
Console.WriteLine($"{lab.Title}: {lab.CalculateGrade():F2}%");

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
Console.WriteLine("--- Grade Report ---");
foreach (var item in assessments)
{
Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
}
}

IGradable[] cohortAssessments = [
new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
];
PrintGradeReport(cohortAssessments);

var validStudent = new Student { Id = "S1", Name = "Abebe", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
var service = new EnrollmentService();
var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");

try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
    Console.WriteLine($"Guard Caught: {ex.ParamName}");
}

try
{
    var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 0 };
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}");
}
List<Student> students = [
    new Student{ Id = "S1", Name = "Abebe", Age = 20, GPA = 3.8m },
    new Student{ Id = "S2", Name = "Kidane", Age =21, GPA=3.2m },
    new Student{ Id = "S3", Name = "Dawit", Age = 20, GPA=3.1m },
    new Student{ Id = "S4", Name = "Sara", Age = 23, GPA=3.9m },
    new Student{ Id = "S5", Name = "Frehiwot", Age = 19, GPA=2.0m },
    new Student{ Id = "S6", Name = "Yonas", Age = 24, GPA=3.5m },
    new Student{ Id = "S7", Name = "Meron", Age = 22, GPA=1.8m },
    new Student{ Id = "S8", Name = "Tesfaye", Age = 21, GPA=2.9m },
];

var leaderboard = students
    .Where(s => s.GPA >= 3.5m)
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name)
    .ToList();

    Console.WriteLine($"Found {leaderboard.Count} HonorStudents");
    foreach (var name in leaderboard)
    {
        Console.WriteLine($"-{name}");
    }

   decimal averageGPA = students.Average(s => s.GPA);
   Console.WriteLine($"\nClassAverage GPA: {averageGPA:F2}");

   var standingGroups = students.GroupBy(s => s.GPA switch
   {
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _ => "Academic Warning"
   });

Console.WriteLine("\n--- Academic Standing Report ---");
foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):"); 
    foreach (var student in group)
    {
        Console.WriteLine($"- {s.Name} (GPA: {s.GPA:F2})");
    }
}
String[] backendCourses= ["C#", "ASP.NET Core", ];
String[] frontendCourses= ["TypeScript", "Angular"];

String[] allCourses = [..backendCourses, ..frontendCourses];
Console.WriteLine($"\nFull Curriculum: {string.Join(", ", allCourses)}");

