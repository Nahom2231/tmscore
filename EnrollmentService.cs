public class EnrollmentService{
    public EnrollmentRecord ProcessRegistration(Student student, Course course)
    {
        if (student == null)
        {
            throw new ArgumentNullException(nameof(student));
        }
        if (course == null)
        {
            throw new ArgumentNullException(nameof(course));
        }
        if (course.Capacity <= 0)
        {
            throw new InvalidOperationException("Course Capacity is full or invalid.");
        }
        string standing= student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic warning"
        };
        Console.WriteLine($"{student.Name}is in {standing}.");

        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}