using System.Diagnostics;
using System.Runtime.CompilerServices;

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
    foreach (var Student in group)
    {
        Console.WriteLine($"- {s.Name} (GPA: {s.GPA:F2})");
    }
}
String[] backendCourses= ["C#", "ASP.NET Core", ];
String[] frontendCourses= ["TypeScript", "Angular"];

String[] allCourses = [..backendCourses, ..frontendCourses];
Console.WriteLine($"\nFull Curriculum: {string.Join(", ", allCourses)}");

var sw= Stopwatch.StartNew();
for (int i=0;i<5; i++)
{
    Thread.Sleep(300);

}
Console.WriteLine($"Blocking Sequential:{sw.ElapsedMilliseconds}ms");
sw.Restart();
for (int i = 0; i < 5; i++)
{
await Task.Delay(300); 
}
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");
sw.Restart();
var tasks=Enumerable.Range(0,5).Select(_=>Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");

async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($" Fetching{id}...");
    await Task.Delay(300);
    return new Student
    {
        Id=id,
        Name=$"Student-{id}",
        Age=20,
        GPA= id switch
        {
        "S1" => 3.8m,
        "S2" => 2.4m,
        "S3" => 3.5m,
        "S4" => 1.9m,
        "S5" => 3.2m,
        _=> 2.5m
        }
    };
}
async Task<Course> FetchcourseAsync(string code)
{
    Console.WriteLine($"Fetching course{code}...");
    await Task.Delay(200);
    return new Course
    {
        Code =code,
        Title=$"Course-{code}",
        Capacity=code switch
        {
          "CRS-101"=>2,
          "CRS-201"=>30,
          "CRS-301"=>15,
          _=>25  
        }
    };
}
sw.Restart();
string[] studentIds=["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes=["CRS-101", "CRS201","CRS301"];

var studentTasks= studentIds.Select(id=>FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code=>FetchcourseAsync(code));

Student[] student=await Task.WhenAll(studentTasks);
Course[] courses=await Task.WhenAll(courseTasks);
Console.WriteLine($"\nLoaded{student.Length}students and {courses.Length}courses in {sw.ElapsedMilliseconds}ms");
foreach (var Student in students)
{
    Console.WriteLine($"{s.Name} GPA:{s.GPA}");
}
var enrollcourse=new Course {Code="CRS-101", Title="C# Mastery", Capacity=2};
var enrollservice=new EnrollmentService();
var enrollments=new List<EnrollmentRecord>();

var failures =new List <string>();
  sw.Restart();
  foreach(var Student in students)
{
    try
    {
        var record=enrollservice.ProcessRegistration(Student, enrollcourse);
        enrollcourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($"Enrolled: {Student.Name}");
    } 
    catch(InvalidOperationException ex)
    {
        failures.Add($"{Student.Name}: {ex.Message}");
        Console.WriteLine($" Rejected : {Student.Name} {ex.Message}");
    }

}
async Task SendConfirmationAsync(Student student)
{
    try
    {
        await Task.Delay(100);
        Console.WriteLine($"Email sent to {student.Name}");
    }
    catch (Exception ex)
    {
        
        Console.WriteLine($"Email failed for {student.Name}:{ex.Message}");
    }
}

try
{
    var overflowCourse=new Course{Code="CRS-999", Title="Overflow Test", Capacity=0};
    enrollservice.ProcessRegistration(
        new Student {Id="S99",Name="Test", Age=20,GPA=3.0m},
        overflowCourse
    );
    }
    catch (CapacityReachedException ex)
    {
     Console.WriteLine($"Domainexception caught: {ex.Message}");  
     Console.WriteLine($"Course: {ex.CourseCode}"); 
     Console.WriteLine($" Message: {ex.Message}");
    }

    sw.Stop();

    decimal classAverage= student.Length > 0 ? 
    students.Average(s => s.GPA) 
    : 0m;
    Console.WriteLine($"\n==============ENROLLMENT SUMMARY==============");
    Console.WriteLine($"Total students loaded: {student.Length}");
    Console.WriteLine($"Successfully enrollments: {enrollments.Count}");
    Console.WriteLine($"Failed Enrollments: {failures.Count}");
    Console.WriteLine($"Class Average GPA: {classAverage:F2}");
    Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");
    if (failures.Count > 0)
    {
        Console.WriteLine("\n--- Enrollment Failures ---");
        foreach (var failure in failures)
        {
            Console.WriteLine($" {failure}");
        }
    }

    Console.WriteLine("==================================");
