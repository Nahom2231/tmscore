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