using System;

namespace TmsCore;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // ✅ GUARD CLAUSES (fail fast)

        if (student is null)
            throw new ArgumentNullException(nameof(student));

        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (course.Capacity <= 0)
            throw new InvalidOperationException("Course capacity is invalid.");

        if (course.EnrolledCount >= course.Capacity)
            throw new CapacityReachedException(course.Code);

        // ✅ SWITCH EXPRESSION (classification)
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic Warning"
        };

        Console.WriteLine($"{student.Name} is in {standing}");

        // (optional but good simulation)
        course.EnrolledCount++;

        // ✅ RETURN RECORD
        return new EnrollmentRecord(
            student.Id,
            course.Code,
            DateTime.UtcNow
        );
    }
}


