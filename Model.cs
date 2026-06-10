// namespace TmsCore;
// // public class Student
// // {
// //     public string Id;
// //      public string Name; 
// //      public int Age;
// //       public decimal GPA;

// // }
// class Student
// {
//     public string Id { get; set; }
//     public string Name { get; set; }
//     public int Age { get; set; }
//     public decimal GPA { get; set; }
// }

// class Course
// {
//     public string Code { get; set; }
//     public string Title { get; set; }
//     public int Capacity { get; set; }
// }



namespace TmsCore;

// 1. RECORD (immutability)
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// 2. COURSE (validation using field)
public class Course
{
    public required string Code { get; init; }

    public required string Title
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Title cannot be empty or whitespace.");
    }

    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Capacity must be greater than zero.");
    }

    public int EnrolledCount { get; set; }
}

// 3. STUDENT (validation)
public class Student
{
    public required string Id { get; init; }

    public required string Name
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Name cannot be empty or whitespace.");
    }

    public int Age
    {
        get;
        set => field = value is >= 16 and <= 100
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Age must be 16–100.");
    }

    public decimal GPA
    {
        get;
        set => field = value is >= 0.0m and <= 4.0m
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "GPA must be 0.0–4.0.");
    }
}

// 4. INTERFACE
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

// 5. QUIZ
public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }

    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0) return 0m;
        return (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

// 6. LAB
public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }

    public decimal CalculateGrade()
    {
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}


public class TmsDatabaseException : Exception
{
    public string Operation { get; }

    public TmsDatabaseException(string operation, string message)
        : base(message)
    {
        Operation = operation;
    }

    public TmsDatabaseException(string operation, string message, Exception innerException)
        : base(message, innerException)
    {
        Operation = operation;
    }
}

public class CapacityReachedException : InvalidOperationException
{
    public string CourseCode { get; }

    public CapacityReachedException(string courseCode)
        : base($"Course {courseCode} has reached maximum capacity.")
    {
        CourseCode = courseCode;
    }

    public CapacityReachedException(string courseCode, Exception innerException)
        : base($"Course {courseCode} has reached maximum capacity.", innerException)
    {
        CourseCode = courseCode;
    }
}