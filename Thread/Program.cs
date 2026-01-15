// using System;;
// class Program
// {


//     public static void Main(String[] args)
//     {
        
//     }
// }









// Scenario-Based LINQ Coding Assessment
// Role: C# / .NET Backend Developer
// Time Limit: 45 Minutes
// Difficulty: Intermediate → Advanced
// Technology: C#, LINQ (Method Syntax preferred)

// 📘 Business Context
// You are part of the backend engineering team for an Enterprise Workforce Management System used by a growing organization.
// The system manages:
// Employees and departments
// Project assignments
// Employee skill sets
// Salary and workforce analytics
// Management, HR, and Project Leads rely on efficient LINQ queries to generate real-time reports.
// Domain Model


//     class Employee
//     {
//         public int Id { get; set; }
//         public string Name { get; set; }
//         public string Department { get; set; }
//         public decimal Salary { get; set; }
//         public List<string> Skills { get; set; }
//     }

//     class Project
//     {
//         public int ProjectId { get; set; }
//         public int EmployeeId { get; set; }
//         public string ProjectName { get; set; }
//     }

// Assume the following collections are already populated:
// List<Employee> employees;
// List<Project> projects;
// 📋 Assessment Guidelines
// ✔ Use LINQ only (no loops)
// ✔ Prefer Method Syntax
// ✔ Code should be readable and production-ready
// ❌ Do not use SQL
// ❌ Do not mutate original collections

// 🟢 Section 1 – HR Analytics (10 Minutes)
// 1.1 Salary Review Candidates
// HR needs a list of employees earning more than ₹60,000 for annual salary review.
// 📤 Output: List<Employee>

// 1.2 Employee Name Directory
// Generate a list containing only employee names for internal communication.
// 📤 Output: List<string>

// 1.3 HR Department Presence
// Check whether the organization currently has any employee in the HR department.
// 📤 Output: bool

// 🟡 Section 2 – Management Insights (15 Minutes)
// 2.1 Department-Wise Headcount
// Create a report showing number of employees in each department.
// 📤 Output:
// { Department, Count }

// 2.2 Highest-Paid Employee
// Identify the highest-paid employee in the organization.
// 📤 Output: Employee

// 2.3 Salary-Based Sorting
// Produce a list of employees:
// Sorted by salary (descending)
// If salaries match, sorted by name (ascending)
// 📤 Output: List<Employee>

// 🔵 Section 3 – Project & Skill Intelligence (10 Minutes)
// 3.1 Project Allocation Report
// Generate a report showing which employees are working on which projects.
// 📤 Output:
// { EmployeeName, ProjectName }

// 3.2 Unassigned Employees
// Identify employees who are not assigned to any project.
// 📤 Output: List<Employee>

// 3.3 Organization-Wide Skill Inventory
// Create a distinct list of all skills available across the organization.
// 📤 Output: List<string>

// 🔴 Section 4 – Advanced Workforce Analytics (10 Minutes)
// 4.1 Top Earners by Department
// For each department, retrieve the top 3 highest-paid employees.
// 📤 Output:
// {
//     Department,
//     TopEmployees
// }

// 4.2 Duplicate Data Cleanup
// Remove duplicate employee records based on Employee.Id.
// 📤 Output: List<Employee>

// 4.3 Employee List Pagination
// Implement pagination for employee records.
// Inputs:
// int pageNumber;
// int pageSize = 5;
// 📤 Output: List<Employee>





//Ques.


// using System;
// using System.Collections.Generic;
// using System.Linq;

// public class Program
// {
//     // Predefined sorted dictionary
//     public static SortedDictionary<string, long> itemDetails =
//         new SortedDictionary<string, long>()
//         {
//             { "Laptop", 150 },
//             { "Mobile", 300 },
//             { "Tablet", 120 },
//             { "Headphones", 80 },
//             { "SmartWatch", 200 }
//         };

//     // Find item by sold count
//     public static SortedDictionary<string, long> FindItemDetails(long soldCount)
//     {
//         SortedDictionary<string, long> result = new SortedDictionary<string, long>();

//         foreach (var item in itemDetails)
//         {
//             if (item.Value == soldCount)
//             {
//                 result.Add(item.Key, item.Value);
//                 break;
//             }
//         }

//         return result;
//     }

//     // Find minimum and maximum sold items
//     public static List<string> FindMinandMaxSoldItems()
//     {
//         long min = itemDetails.Values.Min();
//         long max = itemDetails.Values.Max();

//         string minItem = itemDetails.First(x => x.Value == min).Key;
//         string maxItem = itemDetails.First(x => x.Value == max).Key;

//         return new List<string> { minItem, maxItem };
//     }

//     // Sort items by sold count
//     public static Dictionary<string, long> SortByCount()
//     {
//         return itemDetails
//             .OrderBy(x => x.Value)
//             .ToDictionary(x => x.Key, x => x.Value);
//     }

//     public static void Main()
//     {
//         long soldCount = long.Parse(Console.ReadLine());

//         // Find item details
//         var foundItems = FindItemDetails(soldCount);

//         if (foundItems.Count == 0)
//         {
//             Console.WriteLine("Invalid sold count");
//         }
//         else
//         {
//             foreach (var item in foundItems)
//             {
//                 Console.WriteLine($"{item.Key} {item.Value}");
//             }
//         }

//         // Min and Max sold items
//         var minMaxItems = FindMinandMaxSoldItems();
//         Console.WriteLine("Minimum Sold Item: " + minMaxItems[0]);
//         Console.WriteLine("Maximum Sold Item: " + minMaxItems[1]);

//         // Sorted output
//         var sortedItems = SortByCount();
//         foreach (var item in sortedItems)
//         {
//             Console.WriteLine($"{item.Key} {item.Value}");
//         }
//     }
// }





//Ques.


// using System;
// using System.Collections.Generic;
// using System.Linq;

// public class Movie
// {
//     public string Title { get; set; }
//     public string Artist { get; set; }
//     public string Genre { get; set; }
//     public int Ratings { get; set; }
// }

// public class Program
// {
//     public static List<Movie> MovieList = new List<Movie>();

//     // Add movie details
//     public static void AddMovie(string MovieDetails)
//     {
//         string[] data = MovieDetails.Split(',');

//         Movie movie = new Movie
//         {
//             Title = data[0],
//             Artist = data[1],
//             Genre = data[2],
//             Ratings = int.Parse(data[3])
//         };

//         MovieList.Add(movie);
//     }

//     // View movies by genre
//     public static List<Movie> ViewMoviesByGenre(string genre)
//     {
//         return MovieList
//             .Where(m => m.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
//             .ToList();
//     }

//     // View movies sorted by ratings
//     public static List<Movie> ViewMoviesByRatings()
//     {
//         return MovieList
//             .OrderBy(m => m.Ratings)
//             .ToList();
//     }

//     public static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());

//         // Read movie details
//         for (int i = 0; i < n; i++)
//         {
//             AddMovie(Console.ReadLine());
//         }

//         string genre = Console.ReadLine();

//         // Movies by genre
//         List<Movie> genreMovies = ViewMoviesByGenre(genre);

//         if (genreMovies.Count == 0)
//         {
//             Console.WriteLine($"No Movies found in genre {genre}");
//         }
//         else
//         {
//             foreach (var movie in genreMovies)
//             {
//                 Console.WriteLine($"{movie.Title},{movie.Artist},{movie.Genre},{movie.Ratings}");
//             }
//         }

//         // Movies sorted by ratings
//         List<Movie> sortedMovies = ViewMoviesByRatings();
//         foreach (var movie in sortedMovies)
//         {
//             Console.WriteLine($"{movie.Title},{movie.Artist},{movie.Genre},{movie.Ratings}");
//         }
//     }
// }




//Ques3.

// using System;
// using System.Collections.Generic;

// public class Program
// {
//     // Already provided in template
//     public static List<int> NumberList = new List<int>();

//     // Add numbers to the list
//     public static void AddNumbers(int Numbers)
//     {
//         NumberList.Add(Numbers);
//     }

//     // Calculate GPA
//     public static double GetGPAScored()
//     {
//         if (NumberList.Count == 0)
//         {
//             return -1;
//         }

//         int creditPoint = 3;
//         int totalCredits = NumberList.Count * creditPoint;
//         int totalScore = 0;

//         foreach (int num in NumberList)
//         {
//             totalScore += num * creditPoint;
//         }

//         return (double)totalScore / totalCredits;
//     }

//     // Get grade based on GPA
//     public static char GetGradeScored(double gpa)
//     {
//         if (gpa < 5 || gpa > 10)
//         {
//             return '\0';
//         }

//         if (gpa == 10) return 'S';
//         else if (gpa >= 9) return 'A';
//         else if (gpa >= 8) return 'B';
//         else if (gpa >= 7) return 'C';
//         else if (gpa >= 6) return 'D';
//         else return 'E';
//     }

//     public static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());

//         for (int i = 0; i < n; i++)
//         {
//             AddNumbers(int.Parse(Console.ReadLine()));
//         }

//         double gpa = GetGPAScored();

//         if (gpa == -1)
//         {
//             Console.WriteLine("No Numbers Available");
//             return;
//         }

//         Console.WriteLine(gpa);

//         char grade = GetGradeScored(gpa);

//         if (grade == '\0')
//         {
//             Console.WriteLine("Invalid GPA");
//         }
//         else
//         {
//             Console.WriteLine(grade);
//         }
//     }
// }

