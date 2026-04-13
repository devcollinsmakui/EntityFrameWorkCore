using EfCoreNContext.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensibility;

namespace EfCoreNContext;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();

        // AddBranches(context);
        // AddStudents(context);
        // UpdateData(context, 1);
        // UpdateAndDetach(context);
        // DeleteData(context, 2);
        // GetAllStudents(context);
        // SearchStudent(context, "mary");
        // FilterStudent(context,"Computer Science","Male");
        // GroupStudents(context);
        JoinData(context);
    }
    //Searching...
    public static void SearchStudent(AppDbContext context, string text)
    {
        var searchResult = context.Students.Where(s => s.FirstName.Contains(text) || s.LastName.Contains(text)).ToList();

        if (searchResult.Any())
        {
            Console.WriteLine(new String('-', 80));
            Console.WriteLine("Search Results.");
            Console.WriteLine(new String('-', 80));
            searchResult.ForEach(s => Console.WriteLine($"First Name: {s.FirstName}\tLast Name: {s.LastName}\tEmail: {s.Email}"));
            Console.WriteLine(new String('-', 80));
        }
    }

    //Filtering...
    public static void FilterStudent(AppDbContext context, string branchName, string? gender)
    {
        var filteredStudents = context.Students.Include(s => s.Branch)
        .Where(s => s.Branch.BranchName == branchName && s.Gender == gender).ToList();

        if (filteredStudents.Any())
        {
            Console.WriteLine(new String('-', 100));
            Console.WriteLine("Filtered Results.");
            Console.WriteLine(new String('-', 100));
            filteredStudents.ForEach(s => Console.WriteLine($"First Name: {s.FirstName}\tLast Name: {s.LastName}\tBranch Name: {s.Branch.BranchName}\tGender: {s.Gender}"));
            Console.WriteLine(new String('-', 100));
        }
    }

    //Grouping...
    public static void GroupStudents(AppDbContext context)
    {
        var groupedStudents = context.Students.Include(s => s.Branch)
        .GroupBy(s => s.Branch.BranchName).Select(g => new
        {
            BranchName = g.Key,
            StudentCount = g.Count(),
            Students = g.ToList()
        }).ToList();

        if (groupedStudents.Any())
        {
            foreach (var item in groupedStudents)
            {
                Console.WriteLine($"\nBranch: {item.BranchName},\tNumber of Students: {item.StudentCount}");
                Console.WriteLine(new String('-', 100));
                item.Students.ForEach(s => Console.WriteLine($"First Name: {s.FirstName}\tLast Name: {s.LastName}\tEmail: {s.Email}\tEnrollment Date: {s.EnrollmentDate.ToShortDateString()}"));
                Console.WriteLine(new String('-', 100));
            }
        }
        else
        {
            Console.WriteLine("No students found!");
        }
    }

    //Joining
    public static void JoinData(AppDbContext context)
    {
        var joinedData = context.Students.Join(context.Branches, st => st.Branch.BranchId, br => br.BranchId,
        (st, br) => new
        {
            st.FirstName,
            st.LastName,
            st.Email,
            st.EnrollmentDate,
            br.BranchName
        }).ToList();

        if (joinedData.Any())
        {
            Console.WriteLine(new String('-', 100));
            joinedData.ForEach(s => Console.WriteLine($"First Name: {s.FirstName}\tLast Name: {s.LastName}\tEmail: {s.Email}\tBranch Name: {s.BranchName}"));
            Console.WriteLine(new String('-', 100));
        }
        else
        {
            Console.WriteLine("No data found");
        }
    }

    public static void AddBranches(AppDbContext context)
    {
        var branch1 = new Branch
        {
            BranchName = "Computer Science",
            Description = "Software Engineering and more",
            PhoneNumber = "745083702",
            Email = "bcs@gmail.com"
        };
        var branch2 = new Branch
        {
            BranchName = "Information Technology",
            Description = "Information, communication, technology",
            PhoneNumber = "745083702",
            Email = "ted@gmail.com"
        };

        try
        {
            // DbSet.Add - adding branch objects to the Branches DbSet.
            Console.WriteLine("Entity state before adding.");
            Console.WriteLine($"Branch 1: {context.Entry(branch1).State}");
            Console.WriteLine($"Branch 2: {context.Entry(branch2).State}");
            context.Branches.Add(branch1);
            context.Branches.Add(branch2);

            Console.WriteLine("Entity state after adding.");
            Console.WriteLine($"Branch 1: {context.Entry(branch1).State}");
            Console.WriteLine($"Branch 2: {context.Entry(branch2).State}");

            // DbContext.Add
            // context.Add(branch1);
            // context.Add(branch2);

            context.SaveChanges();
            Console.WriteLine("Branches added successfully");
            Console.WriteLine("Entity state after SaveChanges.");
            Console.WriteLine($"Branch 1: {context.Entry(branch1).State}");
            Console.WriteLine($"Branch 2: {context.Entry(branch2).State}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static void AddStudents(AppDbContext context)
    {
        var csBranch = context.Branches.FirstOrDefault(b => b.BranchName == "Computer Science");
        var itBranch = context.Branches.FirstOrDefault(b => b.BranchName == "Information Technology");

        var student1 = new Student
        {
            FirstName = "Ronny",
            LastName = "Omondi",
            DateOfBirth = new DateTime(2002, 4, 11),
            Gender = "Male",
            Email = "omondi@gmail.com",
            PhoneNumber = "0722000000",
            EnrollmentDate = DateTime.Now,
            Branch = csBranch
        };

        var student2 = new Student
        {
            FirstName = "Victor",
            LastName = "Kiprotich",
            DateOfBirth = new DateTime(2001, 5, 12),
            Gender = "Male",
            Email = "victor123@gmail.com",
            PhoneNumber = "0714566721",
            EnrollmentDate = DateTime.Now,
            Branch = itBranch
        };

        try
        {
            // DbSet.Add
            context.Students.Add(student1);
            context.Students.Add(student2);

            // Alternatively.
            // context.Add(student1);
            // context.Add(student2);

            context.SaveChanges();
            Console.WriteLine("Students added successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static void UpdateData(AppDbContext context, int id)
    {
        try
        {
            var student = context.Students.Find(id);

            if (student != null)
            {
                student.FirstName = "Elvis";
                student.LastName = "Wachira";
                student.Email = "wachira42@gmail.com";

                context.SaveChanges();

                Console.WriteLine("Student data updated successfully");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static void UpdateAndDetach(AppDbContext context)
    {
        try
        {
            var students = context.Students.Where(s => s.Email.Contains("gmail.com")).ToList();

            foreach (var student in students)
            {
                student.Email = ReplaceDomain(student.Email, "yahoo.com");

                context.SaveChanges();

                Console.WriteLine($"Email updated to: {student.Email}");
                context.Entry(student).State = EntityState.Detached;
            }
            Console.WriteLine("All students processed successfully.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    static string ReplaceDomain(string email, string newDomain)
    {
        var atIndex = email.IndexOf('@');
        if (atIndex >= 0)
        {
            return email.Substring(0, atIndex + 1) + newDomain;
        }
        return email; // In case the email doesn't contain '@', return it as is
    }

    public static void DeleteData(AppDbContext context, int id)
    {
        try
        {
            var student = context.Students.Find(id);

            if (student != null)
            {
                context.Students.Remove(student);

                context.SaveChanges();
                Console.WriteLine("Record deleted successfully");
            }
            else
            {
                Console.WriteLine("student not found");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public static void GetAllStudents(AppDbContext context)
    {
        var students = context.Students.Include(s => s.Branch).ToList();

        Console.WriteLine("Students");

        students.ForEach(s => Console.WriteLine($"{s.StudentId}\t{s.FirstName}"));
    }
}

//Source: https://dotnettutorials.net/lesson/linq-to-entities-in-entity-framework-core/