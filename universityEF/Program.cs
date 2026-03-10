using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using universityEF.Context;
using universityEF.Models;

namespace universityEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new UniversityContext();


            var Users = new List<User>
            {
                new User { UserName = "Ihab.A", FirstName = "Ihab", LastName = "Abuwarda", EmailAddress = "ihababuwarda@gmail.com", Role = "Student", PhoneNumber = "+905358705084" },
                new User { UserName = "Ahmad.A", FirstName = "Ahmad", LastName = "Ater", EmailAddress = "ahmadAter@gmail.com", Role = "Student", PhoneNumber = "+905358405564" },
                new User { UserName = "Wasem.H", FirstName = "Wasem", LastName = "Alhariri", EmailAddress = "WasemH@gmail.com", Role = "Student", PhoneNumber = "+905333765654" },
                new User { UserName = "Abed.F", FirstName = "Abed", LastName = "Fateh", EmailAddress = "AbedFateh@gmail.com", Role = "Student", PhoneNumber = "+905358893354" },
                new User { UserName = "Ismael.M", FirstName = "Ismael", LastName = "Mousa", EmailAddress = "Ismaelmousa@gmail.com", Role = "Student", PhoneNumber = "+905366789784" },
                new User { UserName = "Sami.H", FirstName = "Sami", LastName = "Hijazi", EmailAddress = "samiH@gmail.com", Role = "Teacher", PhoneNumber = "+905346889894" },
                new User { UserName = "Feryal.T", FirstName = "Feryal", LastName = "Tulimat", EmailAddress = "feryalT@gmail.com", Role = "Teacher", PhoneNumber = "+905366737863" }
            };

            context.Users.AddRange(Users);
            context.SaveChanges();

            //to get a random date between -30 and +60 days from now for assignment due dates
            var random = new Random();
            DateTime GetRandomDate() => DateTime.Now.AddDays(random.Next(-30, 61));
            var users = context.Users.ToList();

            //adding 5 courses with 5 assignments each, assigned to the two teachers
            var csharpCourse = new Course
            {
                CourseName = "C#",
                TeacherId = users[6].UserId,
                StartDate = GetRandomDate(),
                EndDate = GetRandomDate(),
                Syllabus = new Syllabus { Description = "Mastering C#" },
                Assignments = new List<Assignment>
            {
                new Assignment { Title = "Variables", Description = "Learn basic variables", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Loops and Arrays", Description = "Practice loops", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Methods", Description = "Write reusable methods", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Classes and Objects", Description = "Intro to objects", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "OOP", Description = "Object Oriented Programming", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() }
            }
            };


            var efCourse = new Course
            {
                CourseName = "Entity Framework",
                TeacherId = users[6].UserId,
                StartDate = GetRandomDate(),
                EndDate = GetRandomDate(),
                Syllabus = new Syllabus { Description = "learning Entity Framework" },
                Assignments = new List<Assignment>
            {
                new Assignment { Title = "Setup", Description = "Install packages and configure DbContext", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Migrations", Description = "Create and apply database migrations", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "LINQ", Description = "Write basic LINQ queries", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Eager Loading", Description = "Use Include and ThenInclude", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "lazy loading", Description = "Understand proxies and lazy loading", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() }
            }
            };


            var webApiCourse = new Course
            {
                CourseName = "Web API",
                TeacherId = users[5].UserId,
                StartDate = GetRandomDate(),
                EndDate = GetRandomDate(),
                Syllabus = new Syllabus { Description = "learning API" },
                Assignments = new List<Assignment>
            {
                new Assignment { Title = "Architecture", Description = "Understand RESTful principles", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "DTOs", Description = "Create Data Transfer Objects", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Task with DTOs", Description = "Map entities to DTOs", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "JWT Auth", Description = "Implement token-based security", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Final task", Description = "Build a complete API endpoint", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() }
            }
            };


            var reactCourse = new Course
            {
                CourseName = "React",
                TeacherId = users[5].UserId,
                StartDate = GetRandomDate(),
                EndDate = GetRandomDate(),
                Syllabus = new Syllabus { Description = "learning React" },
                Assignments = new List<Assignment>
            {
                new Assignment { Title = "Components", Description = "Build functional components", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "State", Description = "Manage component state", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Hooks", Description = "Use useState and useEffect", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "React Router dom", Description = "Implement client-side routing", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Auth with react", Description = "Handle user authentication", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() }
            }
            };


            var sqlCourse = new Course
            {
                CourseName = "SQL",
                TeacherId = users[5].UserId,
                StartDate = GetRandomDate(),
                EndDate = GetRandomDate(),
                Syllabus = new Syllabus { Description = "learining SQL" },
                Assignments = new List<Assignment>
            {
                new Assignment { Title = "Selects", Description = "Write basic SELECT queries", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Joins", Description = "Combine data with INNER and LEFT JOINs", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "task with joins", Description = "Practice complex joins", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Storing func", Description = "Write stored procedures and functions", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() },
                new Assignment { Title = "Final", Description = "Complete database schema project", Weight = 20, MaxGrade = 100, DueDate = GetRandomDate() }
            }
            };
            context.Courses.AddRange(csharpCourse, efCourse, webApiCourse, reactCourse, sqlCourse);
            context.SaveChanges();



            var dbCsharpCourse = context.Courses.Include(c => c.Assignments).FirstOrDefault(c => c.CourseName == "C#");
            var dbEfCourse = context.Courses.Include(c => c.Assignments).FirstOrDefault(c => c.CourseName == "Entity Framework");
            var dbWebApiCourse = context.Courses.Include(c => c.Assignments).FirstOrDefault(c => c.CourseName == "Web API");
            var dbReactCourse = context.Courses.Include(c => c.Assignments).FirstOrDefault(c => c.CourseName == "React");
            var dbSqlCourse = context.Courses.Include(c => c.Assignments).FirstOrDefault(c => c.CourseName == "SQL");


            var allComments = new List<Comment>
            {
                new Comment { Content = "Great job here!", CreatedDate = DateTime.Now.AddDays(-2), User = users[6], AssignmentId = dbCsharpCourse.Assignments[0].AssignmentId },
                new Comment { Content = "Make sure to use meaningful variable names", CreatedDate = DateTime.Now.AddDays(-5), User = users[5], AssignmentId = dbCsharpCourse.Assignments[1].AssignmentId },

                new Comment { Content = "Don't forget to test the code for errors.", CreatedDate = DateTime.Now.AddDays(-1), User = users[5], AssignmentId = dbEfCourse.Assignments[1].AssignmentId },
                new Comment { Content = "well done.", CreatedDate = DateTime.Now.AddDays(-3), User = users[6], AssignmentId = dbEfCourse.Assignments[2].AssignmentId },

                new Comment { Content = "Your DTO structure is very good", CreatedDate = DateTime.Now.AddDays(-10), User = users[5], AssignmentId = dbWebApiCourse.Assignments[1].AssignmentId },
                new Comment { Content = "Rewrite the code", CreatedDate = DateTime.Now.AddDays(-4), User = users[5], AssignmentId = dbWebApiCourse.Assignments[3].AssignmentId },

                new Comment { Content = "Avoid unnecessary rerenders in this component", CreatedDate = DateTime.Now.AddDays(-6), User = users[5], AssignmentId = dbReactCourse.Assignments[0].AssignmentId },
                new Comment { Content = "The useEffect doesnt work properly", CreatedDate = DateTime.Now.AddDays(-2), User = users[6], AssignmentId = dbReactCourse.Assignments[2].AssignmentId },

                new Comment { Content = " correct but might be slow on bigger scale", CreatedDate = DateTime.Now.AddDays(-8), User = users[6], AssignmentId = dbSqlCourse.Assignments[1].AssignmentId },
                new Comment { Content = "Excellent work", CreatedDate = DateTime.Now.AddDays(-1), User = users[5], AssignmentId = dbSqlCourse.Assignments[3].AssignmentId }
            };

                        var allGrades = new List<Grade>
            {
                // Grades for C# Course
                new Grade { StudentId = users[1].UserId, AssignmentId = dbCsharpCourse.Assignments[0].AssignmentId, Score = 95 },
                new Grade { StudentId = users[2].UserId, AssignmentId = dbCsharpCourse.Assignments[0].AssignmentId, Score = 88 },
                new Grade { StudentId = users[1].UserId, AssignmentId = dbCsharpCourse.Assignments[1].AssignmentId, Score = 70 },

                // Grades for Ef Course
                new Grade { StudentId = users[1].UserId, AssignmentId = dbEfCourse.Assignments[0].AssignmentId, Score = 100 },
                new Grade { StudentId = users[2].UserId, AssignmentId = dbEfCourse.Assignments[0].AssignmentId, Score = 92 },
                new Grade { StudentId = users[2].UserId, AssignmentId = dbEfCourse.Assignments[1].AssignmentId, Score = 85 },

                // Grades for Web API
                new Grade { StudentId = users[1].UserId, AssignmentId = dbWebApiCourse.Assignments[0].AssignmentId, Score = 65 },
                new Grade { StudentId = users[2].UserId, AssignmentId = dbWebApiCourse.Assignments[0].AssignmentId, Score = 78 },

                // Grades for React
                new Grade { StudentId = users[1].UserId, AssignmentId = dbReactCourse.Assignments[0].AssignmentId, Score = 89 },
                new Grade { StudentId = users[2].UserId, AssignmentId = dbReactCourse.Assignments[1].AssignmentId, Score = 91 }
            };


            context.Comments.AddRange(allComments);
            context.Grades.AddRange(allGrades);
            context.SaveChanges();




            Console.WriteLine("\n-------------------------------------------");

            // List all courses
            var courses = context.Courses.Include(c => c.Teacher).Include(c => c.Syllabus).ToList();
            foreach (var c in courses)
            {
                string teacherName = c.Teacher != null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : "No Teacher Assigned";
                Console.WriteLine($"Course: {c.CourseName}");
                Console.WriteLine($"Teacher: {teacherName}");
                Console.WriteLine($"Syllabus: {c.Syllabus?.Description ?? "N/A"}");
            }

            Console.WriteLine("\n-------------------------------------------");



            // Show all assignments for a specific course
            while (true) 
            {
                Console.Write("Enter the course name you want to see assignments for (type 'exit' to quit): ");
                string? CourseInput = Console.ReadLine();
                if (CourseInput?.ToLower() == "exit")
                {
                    Console.WriteLine("Exited");
                    break;
                }

                if (string.IsNullOrWhiteSpace(CourseInput))
                {
                    Console.WriteLine("You didn't enter a course name. Please try again.\n");
                    continue;
                }
                var foundCourse = context.Courses
                    .Include(c => c.Assignments)
                    .Include(c => c.Teacher)
                    .FirstOrDefault(c => c.CourseName.ToLower() == CourseInput.ToLower().Trim());

                if (foundCourse != null)
                {
                    Console.WriteLine("\n-------------------------------------------");
                    Console.WriteLine($"Course: {foundCourse.CourseName}");
                    Console.WriteLine($"Instructor: {foundCourse.Teacher?.FirstName} {foundCourse.Teacher?.LastName}");
                    Console.WriteLine($"Total Assignments: {foundCourse.Assignments.Count}");
                    Console.WriteLine("-------------------------------------------");

                    if (foundCourse.Assignments.Any())
                    {
                        foreach (var assignment in foundCourse.Assignments)
                        {
                            Console.WriteLine($"- [{assignment.Title}]");
                            Console.WriteLine($"  Due Date: {assignment.DueDate.ToShortDateString()}");
                            Console.WriteLine($"  Weight: {assignment.Weight}%");
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("No assignments found for this course.");
                    }
                    Console.WriteLine("-------------------------------------------");

                    break;
                }
                else
                {

                    Console.WriteLine($"The course '{CourseInput}' was not found. Please try again.\n");
                }
            }



            // List all students

            var students = context.Users.Where(u => u.Role == "Student").ToList();

            if (students.Any())
            {
                foreach (var s in students)
                {
                    Console.WriteLine($"ID: {s.UserId} Name: {s.FirstName} {s.LastName}");
                    Console.WriteLine($"Email: {s.EmailAddress}");
                    Console.WriteLine("-----------------------------------");
                }
            }
            else
            {
                Console.WriteLine("No students found in the database");
            }




            //Show all comments for a given assignment

            Console.Write("Enter the Assignment Id to view the comments: ");

            if (int.TryParse(Console.ReadLine(), out int assignmentId))
            {
                var comments = context.Comments.Include(c => c.User).Where(c => c.AssignmentId == assignmentId).ToList();
                var assignmentInfo = context.Assignments.Where(a => a.AssignmentId == assignmentId)
                    .Select(a => new
                    {
                        Title = a.Title,
                        CourseName = a.Course.CourseName
                    }).FirstOrDefault();

                if (assignmentInfo != null)
                {
                    Console.WriteLine($"\nComments for: {assignmentInfo.Title} (Course: {assignmentInfo.CourseName})");

                    if (comments.Any())
                    {
                        foreach (var comment in comments)
                        {
                            string author = $"{comment.User.FirstName} {comment.User.LastName}";
                            Console.WriteLine($"[{comment.CreatedDate}] {author}: {comment.Content}");
                            Console.WriteLine("-----------------------------------");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No comments found for this assignment");
                    }
                }
                else
                {
                    Console.WriteLine($"Assignment ID {assignmentId} does not exist");
                }
            }







            // Show all grades for a student

            Console.Write("Enter the Student ID to view their report card: ");

            if (int.TryParse(Console.ReadLine(), out int studentId))
            {
                var student = context.Users.FirstOrDefault(u => u.UserId == studentId && u.Role == "Student");

                if (student != null)
                {
                    var grades = context.Grades.Include(g => g.Assignment).Where(g => g.StudentId == studentId).ToList();

                    Console.WriteLine($"\nGrade Report for {student.FirstName} {student.LastName}:");

                    if (grades.Any())
                    {
                        foreach (var g in grades)
                        {
                            Console.WriteLine($"{g.Assignment.Title,-20} | {g.Score} Out Of {g.Assignment.MaxGrade}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No grades found for this student yet");
                    }
                }
                else
                {
                    Console.WriteLine("Student wasnot found");
                }
            }



            //List each assignment with its course and the teacher’s full name
            var AssignmentsList = context.Assignments.Include(a => a.Course).ThenInclude(c => c.Teacher).ToList();
            foreach (var a in AssignmentsList)
            {
               
                string courseName = a.Course?.CourseName ?? "Not registered";
                string teacherName = a.Course?.Teacher != null ? $"{a.Course.Teacher.FirstName} {a.Course.Teacher.LastName}" : "Unassigned";

                Console.WriteLine($"{a.Title,-25} | {courseName,-20} | {teacherName}");
                Console.WriteLine(new string('-', 70));
            }




            //Query to show average grade per course

            var courseAverages = context.Grades.Include(g => g.Assignment).ThenInclude(a => a.Course)
            .GroupBy(g => g.Assignment.Course.CourseName)
                .Select(group => new
                {
                    CourseName = group.Key,
                    AverageScore = group.Average(g => g.Score)
                }).ToList();
            foreach (var item in courseAverages)
            {
                Console.WriteLine($"{item.CourseName,-20} | {item.AverageScore:F2}");
            }




            //Create a method to return letter grades (A, B, C, etc.) based on the student’s performance

            var studentName = "Ahmad";
            var studentGrades = context.Grades.Include(g => g.Student).Where(g => g.Student.FirstName == studentName).ToList();

            if (studentGrades.Any())
            {
                double averageScore = studentGrades.Average(g => g.Score);
                string finalLetter = GetLetterGrade(averageScore);

                Console.WriteLine($"\nFinal Grade for {studentName}:");
                Console.WriteLine($"Average Score: {averageScore:F2}%");
                Console.WriteLine($"Letter Grade:  {finalLetter}");
                Console.WriteLine("-------------------------------");
            }
            else
            {
                Console.WriteLine($"No grades found for {studentName}.");
            }



            //Create a method to calculate GPA for a student


            Console.Write("Enter the Student Id to calculate their GPA: ");
            if (int.TryParse(Console.ReadLine(), out int inputId))
            {
                var studentExists = context.Users.Any(u => u.UserId == inputId && u.Role == "Student");

                if (studentExists)
                {
                    double studentGpa = CalculateStudentGPA(inputId, context);
                    Console.WriteLine($"\nThe GPA for Student Id {inputId} is: {studentGpa:F2} / 4.00");
                }
                else
                {
                    Console.WriteLine("Student not found in the database");
                }
            }
            else
            {
                Console.WriteLine("Invalid Id entered");
            }



            //Update a student’s role to “Teacher”

            Console.Write("Enter the user Id of the student you want to update: ");
            if (int.TryParse(Console.ReadLine(), out int inputUserId))
            {
                var UserToUpdate = context.Users.FirstOrDefault(u => u.UserId == inputUserId);

                if (UserToUpdate != null)
                {
                    if (UserToUpdate.Role == "Teacher")
                    {
                        Console.WriteLine($"{UserToUpdate.FirstName} {UserToUpdate.LastName} is already a teacher");
                    }
                    else
                    {
                        UserToUpdate.Role = "Teacher";
                        context.SaveChanges();

                        Console.WriteLine($"{UserToUpdate.FirstName}'s role has been updated to teacher :)");
                    }
                }
                else
                {
                    Console.WriteLine($"Student with ID {inputUserId} was not found");
                }
            }
            else
            {
                Console.WriteLine("Please enter a numerical Id");
            }






            // Delete a specific comment

            Console.Write("Enter the Comment ID you want to delete: ");

            if (int.TryParse(Console.ReadLine(), out int inputCommentId))
            {
                var commentToDelete = context.Comments.FirstOrDefault(c => c.CommentId == inputCommentId);
                if (commentToDelete != null)
                {
                    context.Comments.Remove(commentToDelete);
                    context.SaveChanges();

                    Console.WriteLine($"Comment Id {inputCommentId} has been deleted");
                }
                else
                {
                    Console.WriteLine($"Comment with Id {inputCommentId} was not found");
                }
            }
            else
            {
                Console.WriteLine("Please enter a numerical Id");
            }


        }


        // Converts a numerical grades into a letter grade
        public static string GetLetterGrade(double grades)
        {
            if (grades >= 90) return "A";
            if (grades >= 80) return "B";
            if (grades>= 65) return "C";
            if (grades >= 45) return "D";
            return "F"; 
        }




        // Converts a standard 0-100 score into a 4.0 scale
        public static double ConvertScoreToGPA(double grades)
        {
            if (grades >= 90) return 4.0;
            if (grades >= 80) return 3.0;
            if (grades >= 70) return 2.0;
            if (grades >= 60) return 1.0;

            return 0.0;
        }
        // Takes the Student ID to calculate the final GPA
        public static double CalculateStudentGPA(int studentId, UniversityContext context)
        {
            var studentScores = context.Grades.Where(g => g.StudentId == studentId).Select(g => (double)g.Score).ToList();

            if (!studentScores.Any())
            {
                return 0.0;
            }
            double finalGpa = studentScores.Average(grades => ConvertScoreToGPA(grades));

            return finalGpa;
        }



    }



}


