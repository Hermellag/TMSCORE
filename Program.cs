// // using System.Data.Common;
// // using System.Runtime.Intrinsics.Arm;
// // using System.Security.Cryptography;
// using System;
// using System.Diagnostics;
// using System.Linq;
// using System.Threading.Tasks;
// using TmsCore;


// // using TmsCore;

// // Console.WriteLine("Hello, World!");

// //int Age = 20;

// //List<int> Ages =[12, 20, 30]; // list of intgers

// //Dictionary<string, int> person = new

// //LINQ
// //List<student> students=A
// //new() { Id =Sh1, Name= Abebe, Age= 20, GPA= 20 }
// // new() { Id =Sh1, Name= Abebe, Age= 20, GPA= 20 }
// // new() { Id =Sh1, Name= Abebe, Age= 20, GPA= 20 }
// //var honorStudents = studentsData.Where(s => s.GPA >= 3.0m);
// //Console.WriteLine($"Honer Students") 



// // List<Student>  Students = [
// //    new Student  { Id ="s1", Name= "Abebe", Age= 22, GPA= 3.8m},
// //    new Student  { Id ="s2", Name= "Kidane", Age= 21, GPA= 2.48m},
// //    new Student  { Id ="S3", Name= "Dawit", Age= 20, GPA= 3.1m},
// //    new Student  { Id ="s4", Name= "Sara", Age= 23, GPA= 3.9m},
// //    new Student  { Id ="s5", Name= "Frewot", Age= 19, GPA= 2.0m},
// //    new Student  { Id ="s6", Name= "Yonas", Age= 24, GPA= 3.5m},
// //    new Student  { Id ="s7", Name= "Meron", Age= 22, GPA= 1.8m},
// //    new Student  { Id ="s8", Name= "Tesfaye", Age= 21, GPA= 2.9m},
// // ];  

// // var distniction = Students.Where(s => s.GPA >= 3.5m);//LINQ opration
// // Console.WriteLine( $" the distniction students ; {distniction.Count()}");//display

// // Example of how to loop through the results:

// // var distnictions = Students.Where(s =>s.Age >= 23);
// // Console.WriteLine( $" the distniction  Age ; {distnictions.Count()}");


// // var distinctionss = Students
// //     .Where(s => s.Age >= 23)
// //     .Select(s => new { s.Name, s.Age });
// // foreach (var student in distinctionss){
// // var distnictionss = Students.Select(s => new { s.Name, s.Age });
// // Console.WriteLine( $" the distniction  name and age ; {distnictionss}");

// // }
// // var distinctions = Students
// //     .Where(s => s.Age >= 23)
// //     .Select(s => new { s.Name, s.Age });

// // // Example of how to loop through the results:
// // foreach (var student in distinctions)
// // {
// //     Console.WriteLine($"Name: {student.Name}, Age: {student.Age}");
// // }


// // decimal doublegrant = 1999.99m;
// // decimal totalgrant = doublegrant * 100000;
// // Console.WriteLine($"total garants = (double) : {totalgrant}" );


// //Exercise 6



// // var sw = Stopwatch.StartNew();
// // for (int i = 0; i < 5; i++)
// // {
// // Thread.Sleep(300); 
// // }
// // Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

// // sw.Restart();
// // for (int i = 0; i < 5; i++)
// // {
// // await Task.Delay(300); // Thread released while waiting but still sequential
// // }
// // Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");
// // sw.Restart();
// // var tasks = Enumerable.Range(0, 5).Select(_
// // => Task.Delay(300));
// // await Task.WhenAll(tasks);
// // Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");


// class Program
// {
//     static async Task Main()
//     {
//         Stopwatch sw = new Stopwatch();

//         sw.Start();

//         // Start all fetches simultaneously
//         string[] studentIds = { "S1", "S2", "S3", "S4", "S5" };

//         string[] courseCodes = { "CRS-101", "CRS-201", "CRS-301" };

//         // Create tasks
//         var studentTasks = studentIds.Select(id => FetchStudentAsync(id));

//         var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

//         // Run all student fetches in parallel
//         Student[] students = await Task.WhenAll(studentTasks);

//         // Run all course fetches in parallel
//         Course[] courses = await Task.WhenAll(courseTasks);

//         sw.Stop();

//         Console.WriteLine($"\nLoaded {students.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");

//         Console.WriteLine("\nStudents:");

//         foreach (var s in students)
//         {
//             Console.WriteLine($"{s.Name} GPA: {s.GPA}");
//         }

//         Console.WriteLine("\nCourses:");

//         foreach (var c in courses)
//         {
//             Console.WriteLine($"{c.Title} Capacity: {c.Capacity}");
//         }
//     }

//     // Fetch Student
//     static async Task<Student> FetchStudentAsync(string id)
//     {
//         Console.WriteLine($"Fetching student {id}...");

//         await Task.Delay(300);

//         return new Student
//         {
//             Id = id,
//             Name = $"Student-{id}",
//             Age = 20,

//             GPA = id switch
//             {
//                 "S1" => 3.8m,
//                 "S2" => 2.4m,
//                 "S3" => 3.5m,
//                 "S4" => 1.9m,
//                 "S5" => 3.2m,
//                 _ => 2.5m
//             }
//         };
//     }

//     // Fetch Course
//     static async Task<Course> FetchCourseAsync(string code)
//     {
//         Console.WriteLine($"Fetching course {code}...");

//         await Task.Delay(200);

//         return new Course
//         {
//             Code = code,
//             Title = $"Course-{code}",

//             Capacity = code switch
//             {
//                 "CRS-101" => 25,
//                 "CRS-201" => 30,
//                 "CRS-301" => 15,
//                 _ => 20
//             }
//         };
//     }
// }


using TmsCore;

Console.WriteLine("=== TMS SESSION 1 TESTS ===");

// NULL SAFETY
string? region = null;
Console.WriteLine(region?.ToUpper());
Console.WriteLine(region ?? "Unassigned");

// STUDENT DATA
var student = new Student
{
    Id = "STU-001",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};

Console.WriteLine($"Student: {student.Name}, GPA: {student.GPA}");

// DECIMAL SAFETY
decimal grant = 1999.99m;
decimal total = grant * 100000m;
Console.WriteLine($"Total Grant: {total:F2}");

// RECORD TEST
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

// COURSE VALIDATION TEST
var course = new Course
{
    Code = "CS-401",
    Title = "C# Advanced",
    Capacity = 30
};

Console.WriteLine($"Course: {course.Title}");

// INTERFACE TEST
IGradable[] assessments =
{
    new Quiz { Title = "C# Quiz", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "API Lab", FunctionalityScore = 90, CodeQualityScore = 85 }
};

foreach (var a in assessments)
{
    Console.WriteLine($"{a.Title}: {a.CalculateGrade():F2}%");
}
//session 2

var service = new EnrollmentService();

//  TEST 1: valid
var validStudent = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};

var validCourse = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};

var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");

// TEST 2: null student
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught: {ex.ParamName}");
}

// TEST 3: full course
var fullCourse = new Course
{
    Code = "CS-402",
    Title = "C# Basics",
    Capacity = 1,
    EnrolledCount = 1
};

try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}");
}


List<Student> students =
[
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name)
    .ToList();

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine(name);
}
decimal averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");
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

    foreach (var s in group)
    {
        Console.WriteLine($"{s.Name} GPA: {s.GPA}");
    }
}
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];

string[] allCourses = [..backendCourses, ..frontendCourses, "Capstone"];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");

//Session 3 = Async + Exceptions + Integration



var sw = System.Diagnostics.Stopwatch.StartNew();

//  blocking
for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

// async sequential
sw.Restart();
for (int i = 0; i < 5; i++)
{
    await Task.Delay(300);
}
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

// parallel async (IMPORTANT)
sw.Restart();
var tasks = Enumerable.Range(0, 5)
    .Select(_ => Task.Delay(300));

await Task.WhenAll(tasks);

Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");



//FetchStudentAsync
async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($"Fetching {id}...");

    await Task.Delay(300);

    return new Student
    {
        Id = id,
        Name = $"Student-{id}",
        Age = 20,
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ => 2.5m
        }
    };
}
//FetchCourseAsync
async Task<Course> FetchCourseAsync(string code)
{
    Console.WriteLine($"Fetching course {code}...");

    await Task.Delay(200);

    return new Course
    {
        Code = code,
        Title = $"Course-{code}",
        Capacity = code switch
        {
            "CRS-101" => 25,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ => 20
        }
    };
}


//nn
// LOAD STUDENTS + COURSES IN PARALLEL

sw.Restart();

string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

Student[] loadedStudents = await Task.WhenAll(studentTasks);
Course[] loadedCourses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {loadedStudents.Length} students and {loadedCourses.Length} courses in {sw.ElapsedMilliseconds}ms");

foreach (var s in loadedStudents)
{
    Console.WriteLine($"{s.Name} GPA: {s.GPA}");
}


// ENROLLMENT ENGINE

var enrollCourse = new Course
{
    Code = "CRS-101",
    Title = "C# Mastery",
    Capacity = 2
};

var enrollService = new EnrollmentService();

var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

foreach (var s in loadedStudents)
{
    try
    {
        var record = enrollService.ProcessRegistration(s, enrollCourse);

        enrollCourse.EnrolledCount++;

        enrollments.Add(record);

        Console.WriteLine($"Enrolled: {s.Name}");
    }
    catch (InvalidOperationException ex)
    {
        failures.Add($"{s.Name}: {ex.Message}");

        Console.WriteLine($"Rejected: {s.Name} - {ex.Message}");
    }
}


// CUSTOM EXCEPTION TEST

try
{
    var overflowCourse = new Course
    {
        Code = "CRS-999",
        Title = "Overflow Test",
        Capacity = 0
    };

    enrollService.ProcessRegistration(
        new Student
        {
            Id = "S99",
            Name = "Test",
            Age = 20,
            GPA = 3.0m
        },
        overflowCourse
    );
}
catch (CapacityReachedException ex)
{
    Console.WriteLine("\nDomain exception caught:");
    Console.WriteLine($"Course: {ex.CourseCode}");
    Console.WriteLine($"Message: {ex.Message}");
}


// FINAL REPORT

sw.Stop();

decimal classAverage = loadedStudents.Length > 0
    ? loadedStudents.Average(s => s.GPA)
    : 0m;

Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");

Console.WriteLine($"Total students loaded: {loadedStudents.Length}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}");
Console.WriteLine($"Failed enrollments: {failures.Count}");
Console.WriteLine($"Class average GPA: {classAverage:F2}");
Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---");

    foreach (var failure in failures)
    {
        Console.WriteLine(failure);
    }
}

Console.WriteLine("\n========================================");