// // // // using System;
// // // // using System.Collections;

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         ArrayList studentNames = new ArrayList();
// // // //         string input;

// // // //         Console.WriteLine("Enter student names (type 'stop' to finish):");

// // // //         while (true)
// // // //         {
// // // //             input = Console.ReadLine();

// // // //             if (input.Equals("stop", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }

// // // //             if (IsValidName(input))
// // // //             {
// // // //                 if (IsNameInCollection(studentNames, input))
// // // //                 {
// // // //                     Console.WriteLine(input + " is already in the collection.");
// // // //                 }
// // // //                 else
// // // //                 {
// // // //                     studentNames.Add(input);
// // // //                     Console.WriteLine(input + " added to the collection.");
// // // //                 }
// // // //             }
// // // //             else
// // // //             {
// // // //                 Console.WriteLine("Invalid name. Please enter a non-empty name.");
// // // //             }
// // // //         }

// // // //         DisplayStudentNames(studentNames);
// // // //     }

// // // //     private static bool IsValidName(string name)
// // // //     {
// // // //         return !string.IsNullOrEmpty(name) && !string.IsNullOrWhiteSpace(name);
// // // //     }

// // // //     private static bool IsNameInCollection(ArrayList studentNames, string name)
// // // //     {
// // // //         foreach (object item in studentNames)
// // // //         {
// // // //             if (item.ToString().Equals(name, StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 return true;
// // // //             }
// // // //         }
// // // //         return false;
// // // //     }

// // // //     private static void DisplayStudentNames(ArrayList studentNames)
// // // //     {
// // // //         Console.WriteLine("\nUnique student names entered:");
// // // //         foreach (object name in studentNames)
// // // //         {
// // // //             Console.WriteLine(name);
// // // //         }
// // // //     }
// // // // }








// // // // using System;
// // // // using System.Collections;

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         ArrayList numberList = new ArrayList();

// // // //         while (true)
// // // //         {
// // // //             Console.Write("Enter command (add/remove/display/exit): ");
// // // //             string command = Console.ReadLine();

// // // //             if (command.Equals("add", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 Console.Write("Enter number to add: ");
// // // //                 string input = Console.ReadLine();

// // // //                 if (IsValidNumber(input))
// // // //                 {
// // // //                     int number = int.Parse(input);
// // // //                     AddNumber(numberList, number);
// // // //                 }
// // // //                 else
// // // //                 {
// // // //                     Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //                 }
// // // //             }
// // // //             else if (command.Equals("remove", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 Console.Write("Enter number to remove: ");
// // // //                 string input = Console.ReadLine();

// // // //                 if (IsValidNumber(input))
// // // //                 {
// // // //                     int number = int.Parse(input);
// // // //                     RemoveNumber(numberList, number);
// // // //                 }
// // // //                 else
// // // //                 {
// // // //                     Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //                 }
// // // //             }
// // // //             else if (command.Equals("display", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 DisplayNumbers(numberList);
// // // //             }
// // // //             else if (command.Equals("exit", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }
// // // //             else
// // // //             {
// // // //                 Console.WriteLine("Invalid command.");
// // // //                 break;
// // // //             }
// // // //         }
// // // //     }

// // // //     private static bool IsValidNumber(string input)
// // // //     {
// // // //         return int.TryParse(input, out _);
// // // //     }

// // // //     private static void AddNumber(ArrayList numberList, int number)
// // // //     {
// // // //         numberList.Add(number);
// // // //         Console.WriteLine(number + " added to the number list.");
// // // //     }

// // // //     private static void RemoveNumber(ArrayList numberList, int number)
// // // //     {
// // // //         if (numberList.Contains(number))
// // // //         {
// // // //             numberList.Remove(number);
// // // //             Console.WriteLine(number + " removed from the number list.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine(number + " not found in the number list.");
// // // //         }
// // // //     }

// // // //     private static void DisplayNumbers(ArrayList numberList)
// // // //     {
// // // //         Console.WriteLine("Current numbers in the list:");
// // // //         foreach (object num in numberList)
// // // //         {
// // // //             Console.WriteLine(num);
// // // //         }
// // // //     }
// // // // }










// // // // using System;
// // // // using System.Collections;

// // // // public class Album
// // // // {
// // // //     public string Title { get; set; }
// // // //     public string Artist { get; set; }

// // // //     public Album(string title, string artist)
// // // //     {
// // // //         Title = title;
// // // //         Artist = artist;
// // // //     }

// // // //     public override string ToString()
// // // //     {
// // // //         return $"Title: {Title}, Artist: {Artist}";
// // // //     }
// // // // }

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         ArrayList albums = new ArrayList();
// // // //         string title;
// // // //         string artist;

// // // //         while (true)
// // // //         {
// // // //             Console.Write("Enter album title (or 'quit' to stop): ");
// // // //             title = Console.ReadLine();

// // // //             if (title.Equals("quit", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }

// // // //             if (!IsValidInput(title))
// // // //             {
// // // //                 continue;
// // // //             }

// // // //             Console.Write("Enter artist name: ");
// // // //             artist = Console.ReadLine();

// // // //             if (!IsValidInput(artist))
// // // //             {
// // // //                 continue;
// // // //             }

// // // //             Album album = new Album(title, artist);
// // // //             albums.Add(album);
// // // //         }

// // // //         DisplayAlbums(albums);
// // // //     }

// // // //     private static bool IsValidInput(string input)
// // // //     {
// // // //         return !string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input);
// // // //     }

// // // //     private static void DisplayAlbums(ArrayList albums)
// // // //     {
// // // //         foreach (object album in albums)
// // // //         {
// // // //             Console.WriteLine(album.ToString());
// // // //         }
// // // //     }
// // // // }









// // // // using System;
// // // // using System.Collections.Generic;

// // // // public class Student
// // // // {
// // // //     public int Id { get; set; }
// // // //     public string Name { get; set; }
// // // //     public string Grade { get; set; }
// // // // }

// // // // public class StudentManager
// // // // {
// // // //     public Dictionary<int, Student> Students { get; set; }

// // // //     public StudentManager()
// // // //     {
// // // //         Students = new Dictionary<int, Student>();
// // // //     }

// // // //     public void AddStudent(Student student)
// // // //     {
// // // //         Students[student.Id] = student;
// // // //     }

// // // //     public void DisplayStudents()
// // // //     {
// // // //         Console.WriteLine("Student Information:");
// // // //         foreach (var student in Students.Values)
// // // //         {
// // // //             Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Grade: {student.Grade}");
// // // //         }
// // // //     }
// // // // }

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         StudentManager manager = new StudentManager();

// // // //         Console.Write("Enter the number of students: ");
// // // //         int numberOfStudents = int.Parse(Console.ReadLine());

// // // //         for (int i = 0; i < numberOfStudents; i++)
// // // //         {
// // // //             Console.Write("Enter Student ID: ");
// // // //             int id = int.Parse(Console.ReadLine());

// // // //             Console.Write("Enter Student Name: ");
// // // //             string name = Console.ReadLine();

// // // //             Console.Write("Enter Student Grade: ");
// // // //             string grade = Console.ReadLine();

// // // //             Student student = new Student { Id = id, Name = name, Grade = grade };
// // // //             manager.AddStudent(student);
// // // //         }

// // // //         manager.DisplayStudents();
 
// // // // using System.Collections;

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         ArrayList numberList = new ArrayList();

// // // //         while (true)
// // // //         {
// // // //             Console.Write("Enter command (add/remove/display/exit): ");
// // // //             string command = Console.ReadLine();

// // // //             if (command.Equals("add", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 Console.Write("Enter number to add: ");
// // // //                 string input = Console.ReadLine();

// // // //                 if (IsValidNumber(input))
// // // //                 {
// // // //                     int number = int.Parse(input);
// // // //                     AddNumber(numberList, number);
// // // //                 }
// // // //                 else
// // // //                 {
// // // //                     Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //                 }
// // // //             }
// // // //             else if (command.Equals("remove", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 Console.Write("Enter number to remove: ");
// // // //                 string input = Console.ReadLine();

// // // //                 if (IsValidNumber(input))
// // // //                 {
// // // //                     int number = int.Parse(input);
// // // //                     RemoveNumber(numberList, number);
// // // //                 }
// // // //                 else
// // // //                 {
// // // //                     Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //                 }
// // // //             }
// // // //             else if (command.Equals("display", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 DisplayNumbers(numberList);
// // // //             }
// // // //             else if (command.Equals("exit", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }
// // // //             else
// // // //             {
// // // //                 Console.WriteLine("Invalid command.");
// // // //                 break;
// // // //             }
// // // //         }
// // // //     }

// // // //     private static bool IsValidNumber(string input)
// // // //     {
// // // //         return int.TryParse(input, out _);
// // // //     }

// // // //     private static void AddNumber(ArrayList numberList, int number)
// // // //     {
// // // //         numberList.Add(number);
// // // //         Console.WriteLine(number + " added to the number list.");
// // // //     }

// // // //     private static void RemoveNumber(ArrayList numberList, int number)
// // // //     {
// // // //         if (numberList.Contains(number))
// // // //         {
// // // //             numberList.Remove(number);
// // // //             Console.WriteLine(number + " removed from the number list.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine(number + " not found in the number list.");
// // // //         }
// // // //     }

// // // //     private static void DisplayNumbers(ArrayList numberList)
// // // //     {
// // // //         Console.WriteLine("Current numbers in the list:");
// // // //         foreach (object num in numberList)
// // // //         {
// // // //             Console.WriteLine(num);
// // // //         }
// // // //     }
// // // // }










// // // // using System;
// // // // using System.Collections;

// // // // public class Album
// // // // {
// // // //     public string Title { get; set; }
// // // //     public string Artist { get; set; }

// // // //     public Album(string title, string artist)
// // // //     {
// // // //         Title = title;
// // // //         Artist = artist;
// // // //     }

// // // //     public override string ToString()
// // // //     {
// // // //         return $"Title: {Title}, Artist: {Artist}";
// // // //     }
// // // // }

// // // // public class Program
// // // // {
// // // //     static void Main(string[] args)
// // // //     {
// // // //         ArrayList albums = new ArrayList();
// // // //         string title;
// // // //         string artist;

// // // //         while (true)
// // // //         {
// // // //             Console.Write("Enter album title (or 'quit' to stop): ");
// // // //             title = Console.ReadLine();

// // // //             if (title.Equals("quit", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }

// // // //             if (!IsValidInput(title))
// // // //             {
// // // //                 continue;
// // // //             }

// // // //             Console.Write("Enter artist name: ");
// // // //             artist = Console.ReadLine();

// // // //             if (!IsValidInput(artist))
// // // //             {
// // // //                 continue;
// // // //             }

// // // //             Album album = new Album(title, artist);
// // // //             albums.Add(album);
// // // //         }

// // // //         DisplayAlbums(albums);
// // // //     }

// // // //     private static bool IsValidInput(string input)
// // // //     {
// // // //         return !string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input);
// // // //     }

// // // //     private static void DisplayAlbums(ArrayList albums)
// // // //     {
// // // //         foreach (object album in albums)
// // // //         {
// // // //             Console.WriteLine(album.ToString());
// // // //         }
// // // //     }
// // // // }















// // // // using System;
// // // // using System.Collections.Generic;

// // // // public class Program
// // // // {
// // // //     public static void Main(string[] args)
// // // //     {
// // // //         LinkedList<string> studentList = new LinkedList<string>();

// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("LinkedList Operations:");
// // // //             Console.WriteLine("1. Add Student");
// // // //             Console.WriteLine("2. Display Students");
// // // //             Console.WriteLine("3. Update Student");
// // // //             Console.WriteLine("4. Delete Student by Name");
// // // //             Console.WriteLine("5. Clear List");
// // // //             Console.WriteLine("6. Exit");

// // // //             Console.Write("Enter your choice (1-6): ");
// // // //             int choice = int.Parse(Console.ReadLine());

// // // //             switch (choice)
// // // //             {
// // // //                 case 1:
// // // //                     AddStudent(studentList);
// // // //                     break;

// // // //                 case 2:
// // // //                     DisplayStudents(studentList);
// // // //                     break;

// // // //                 case 3:
// // // //                     UpdateStudent(studentList);
// // // //                     break;

// // // //                 case 4:
// // // //                     DeleteStudentByName(studentList);
// // // //                     break;

// // // //                 case 5:
// // // //                     ClearList(studentList);
// // // //                     break;

// // // //                 case 6:
// // // //                     Console.WriteLine("Exiting...");
// // // //                     return;

// // // //                 default:
// // // //                     Console.WriteLine("Invalid choice.");
// // // //                     break;
// // // //             }
// // // //         }
// // // //     }

// // // //     public static void AddStudent(LinkedList<string> studentList)
// // // //     {
// // // //         Console.Write("Enter student name to add: ");
// // // //         string name = Console.ReadLine();
// // // //         studentList.AddLast(name);
// // // //         Console.WriteLine($"{name} added to the list.");
// // // //     }

// // // //     public static void DisplayStudents(LinkedList<string> studentList)
// // // //     {
// // // //         Console.WriteLine("Students in the list:");
// // // //         foreach (string student in studentList)
// // // //         {
// // // //             Console.WriteLine(student);
// // // //         }
// // // //     }

// // // //     public static void UpdateStudent(LinkedList<string> studentList)
// // // //     {
// // // //         Console.Write("Enter the current student name to update: ");
// // // //         string oldName = Console.ReadLine();

// // // //         LinkedListNode<string> node = studentList.Find(oldName);

// // // //         if (node != null)
// // // //         {
// // // //             Console.Write("Enter the new student name: ");
// // // //             string newName = Console.ReadLine();
// // // //             node.Value = newName;
// // // //             Console.WriteLine($"{oldName} updated to {newName}.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine($"{oldName} not found in the list.");
// // // //         }
// // // //     }

// // // //     public static void DeleteStudentByName(LinkedList<string> studentList)
// // // //     {
// // // //         Console.Write("Enter student name to delete: ");
// // // //         string name = Console.ReadLine();

// // // //         if (studentList.Remove(name))
// // // //         {
// // // //             Console.WriteLine($"{name} removed from the list.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine($"{name} not found in the list.");
// // // //         }
// // // //     }

// // // //     public static void ClearList(LinkedList<string> studentList)
// // // //     {
// // // //         studentList.Clear();
// // // //         Console.WriteLine("The list has been cleared.");
// // // //     }
// // // // }




// // // // using System;
// // // // using System.Collections.Generic;

// // // // public class StringManager
// // // // {
// // // //     public static void Main(string[] args)
// // // //     {
// // // //         HashSet<string> stringSet = new HashSet<string>();

// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("Choose an operation:");
// // // //             Console.WriteLine("1: Create (Add a new string)");
// // // //             Console.WriteLine("2: Read (Display all strings)");
// // // //             Console.WriteLine("3: Update (Update an existing string)");
// // // //             Console.WriteLine("4: Delete (Remove a string)");
// // // //             Console.WriteLine("5: Exit");
// // // //             Console.Write("Enter your choice: ");

// // // //             string choice = Console.ReadLine();

// // // //             switch (choice)
// // // //             {
// // // //                 case "1":
// // // //                     CreateString(stringSet);
// // // //                     break;

// // // //                 case "2":
// // // //                     ReadStrings(stringSet);
// // // //                     break;

// // // //                 case "3":
// // // //                     UpdateString(stringSet);
// // // //                     break;

// // // //                 case "4":
// // // //                     DeleteString(stringSet);
// // // //                     break;

// // // //                 case "5":
// // // //                     Console.WriteLine("Exiting...");
// // // //                     return;

// // // //                 default:
// // // //                     Console.WriteLine("Invalid choice.");
// // // //                     break;
// // // //             }
// // // //         }
// // // //     }

// // // //     public static void CreateString(HashSet<string> stringSet)
// // // //     {
// // // //         Console.Write("Enter the string to add: ");
// // // //         string input = Console.ReadLine();

// // // //         if (stringSet.Add(input))
// // // //         {
// // // //             Console.WriteLine($"'{input}' has been added.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine($"'{input}' already exists in the set.");
// // // //         }
// // // //     }

// // // //     public static void ReadStrings(HashSet<string> stringSet)
// // // //     {
// // // //         Console.WriteLine("Current items in the set:");
// // // //         foreach (string item in stringSet)
// // // //         {
// // // //             Console.WriteLine(item);
// // // //         }
// // // //     }

// // // //     public static void UpdateString(HashSet<string> stringSet)
// // // //     {
// // // //         Console.Write("Enter the string to update: ");
// // // //         string oldString = Console.ReadLine();

// // // //         if (stringSet.Contains(oldString))
// // // //         {
// // // //             Console.Write("Enter the new string: ");
// // // //             string newString = Console.ReadLine();

// // // //             if (!stringSet.Contains(newString))
// // // //             {
// // // //                 stringSet.Remove(oldString);
// // // //                 stringSet.Add(newString);
// // // //                 Console.WriteLine($"'{oldString}' has been updated to '{newString}'.");
// // // //             }
// // // //             else
// // // //             {
// // // //                 Console.WriteLine($"Update failed. '{newString}' already exists in the set.");
// // // //             }
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine($"'{oldString}' does not exist in the set.");
// // // //         }
// // // //     }

// // // //     public static void DeleteString(HashSet<string> stringSet)
// // // //     {
// // // //         Console.Write("Enter the string to delete: ");
// // // //         string input = Console.ReadLine();

// // // //         if (stringSet.Remove(input))
// // // //         {
// // // //             Console.WriteLine($"'{input}' has been removed.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine($"'{input}' does not exist in the set.");
// // // //         }
// // // //     }
// // // // }





// // // //Ques 1.

// // // // using System;
// // // // using System.Collections;

// // // // public class Program
// // // // {
// // // //     public static void Main(string[] args)
// // // //     {
// // // //         ArrayList studentNames = new ArrayList();

// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("Enter the Student Name or stop to finish: ");
// // // //             string input = Console.ReadLine();

// // // //             if (input == null)
// // // //                 break;

// // // //             if (input.Equals("stop", StringComparison.OrdinalIgnoreCase))
// // // //                 break;

// // // //             if (!IsValidName(input))
// // // //                 continue;

// // // //             if (IsNameInCollection(studentNames, input))
// // // //             {
// // // //                 Console.WriteLine(input + " is already in the collection.");
// // // //             }
// // // //             else
// // // //             {
// // // //                 studentNames.Add(input);
// // // //                 Console.WriteLine(input + " added to the collection.");
// // // //             }
// // // //         }

// // // //         DisplayStudentNames(studentNames);
// // // //     }

// // // //     private static bool IsValidName(string name)
// // // //     {
// // // //         return !string.IsNullOrEmpty(name);
// // // //     }

// // // //     private static bool IsNameInCollection(ArrayList studentNames, string name)
// // // //     {
// // // //         foreach (object existingName in studentNames)
// // // //         {
// // // //             if (existingName.ToString().Equals(name, StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 return true;
// // // //             }
// // // //         }
// // // //         return false;
// // // //     }

// // // //     private static void DisplayStudentNames(ArrayList studentNames)
// // // //     {
// // // //         Console.WriteLine("Unique student names entered:");
// // // //         foreach (object name in studentNames)
// // // //         {
// // // //             Console.WriteLine(name);
// // // //         }
// // // //     }
// // // // }




// // // //ques 2.

// // // // using System;
// // // // using System.Collections;

// // // // public class Program
// // // // {
// // // //     private static ArrayList numbers = new ArrayList();

// // // //     public static void Main(string[] args)
// // // //     {
// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("Enter the only one Command from (add, remove, display, exit): ");
// // // //             string command = Console.ReadLine();

// // // //             if (command == null)
// // // //                 break;

// // // //             switch (command.ToLower())
// // // //             {
// // // //                 case "add":
// // // //                     AddNumber();
// // // //                     break;

// // // //                 case "remove":
// // // //                     RemoveNumber();
// // // //                     break;

// // // //                 case "display":
// // // //                     DisplayNumbers();
// // // //                     break;

// // // //                 case "exit":
// // // //                     return;

// // // //                 default:
// // // //                     Console.WriteLine("Invalid command.");
// // // //                     return;
// // // //             }
// // // //         }
// // // //     }

// // // //     private static void AddNumber()
// // // //     {
// // // //         Console.WriteLine("Enter the number to add: ");
// // // //         string input = Console.ReadLine();
// // // //         int number;

// // // //         if (int.TryParse(input, out number))
// // // //         {
// // // //             numbers.Add(number);
// // // //             Console.WriteLine(number + " added to the number list.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //         }
// // // //     }

// // // //     private static void RemoveNumber()
// // // //     {
// // // //         Console.WriteLine("Enter the number to remove: ");
// // // //         string input = Console.ReadLine();
// // // //         int number;

// // // //         if (int.TryParse(input, out number))
// // // //         {
// // // //             if (numbers.Contains(number))
// // // //             {
// // // //                 numbers.Remove(number);
// // // //                 Console.WriteLine(number + " removed from the number list.");
// // // //             }
// // // //             else
// // // //             {
// // // //                 Console.WriteLine(number + " not found in the number list.");
// // // //             }
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine("Invalid input. Please enter a valid number.");
// // // //         }
// // // //     }

// // // //     private static void DisplayNumbers()
// // // //     {

// // // //         Console.WriteLine("Current numbers in the list:");
// // // //         foreach (object num in numbers)
// // // //         {
// // // //             Console.WriteLine(num);
// // // //         }
// // // //     }
// // // // }




// // // //Ques 3.


// // // // using System;
// // // // using System.Collections;

// // // // public class Album
// // // // {
// // // //     public string Title {get; set;}
// // // //     public string Artist {get; set;}

// // // //     public Album (string title, string artist)
// // // //     {
// // // //         Title =title;
// // // //         Artist= artist;
// // // //     }
// // // // }

// // // // public class Program
// // // // {
// // // //     static void Main(String[] args)
// // // //     {

// // // //         ArrayList albums =new ArrayList();
// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("Enter the Title: ");
// // // //             string title= Console.ReadLine();
// // // //             if(title !=null && title.Equals("Quit", StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 break;
// // // //             }
// // // //             Console.WriteLine("Enter the Artist:  ");
// // // //             string artist = Console.ReadLine();
// // // //             if(IsValidInput(title) && IsValidInput(artist))
// // // //             {
// // // //                 albums.Add(new Album(title, artist));
// // // //             }
// // // //         }
// // // //         DisplayAlbums(albums);
// // // //     }
// // // //     private static bool IsValidInput(string input)
// // // //     {
// // // //         return !string.IsNullOrWhiteSpace(input);
// // // //     }
// // // //     private static void DisplayAlbums(ArrayList albums)
// // // //     {
// // // //         foreach(Album album in albums)
// // // //         {
// // // //             Console.WriteLine($"Title: {album.Title}, Artist: {album.Artist}");
// // // //         }
// // // //     }
// // // // }





// // // //Ques 4.

// // // // using System;
// // // // using System.Collections.Generic;

// // // // public class Student
// // // // {
// // // //     public int Id { get; set; }
// // // //     public string Name { get; set; }
// // // //     public string Grade { get; set; }
// // // // }

// // // // public class StudentManager
// // // // {
// // // //     public Dictionary<int, Student> Students { get; set; }

// // // //     public StudentManager()
// // // //     {
// // // //         Students = new Dictionary<int, Student>();
// // // //     }

// // // //     public void AddStudent(Student student)
// // // //     {
// // // //         Students[student.Id] = student; 
// // // //     }

// // // //     public void DisplayStudents()
// // // //     {
// // // //         Console.WriteLine("Student Information:");
// // // //         foreach (var student in Students.Values)
// // // //         {
// // // //             Console.WriteLine(
// // // //                 "ID: " + student.Id +
// // // //                 ", Name: " + student.Name +
// // // //                 ", Grade: " + student.Grade
// // // //             );
// // // //         }
// // // //     }
// // // // }

// // // // public class Program
// // // // {
// // // //     public static void Main(string[] args)
// // // //     {
// // // //         StudentManager manager = new StudentManager();

// // // //         Console.WriteLine("Enter the number of Studnets: ");
// // // //         int count = int.Parse(Console.ReadLine());

// // // //         for (int i = 0; i < count; i++)
// // // //         {
// // // //             Console.WriteLine("Enter the Student ID, Name, and Grade: ");

// // // //             int id = int.Parse(Console.ReadLine());
// // // //             string name = Console.ReadLine();
// // // //             string grade = Console.ReadLine();

// // // //             Student student = new Student
// // // //             {
// // // //                 Id = id,
// // // //                 Name = name,
// // // //                 Grade = grade
// // // //             };

// // // //             manager.AddStudent(student);
// // // //         }

// // // //         manager.DisplayStudents();
// // // //     }
// // // // }



// // // // using System;
// // // // using System.Collections;
// // // // using System.Diagnostics;
// // // // using System.Runtime.InteropServices;
// // // // Collections.Generic;
// // // // public class Program
// // // // {
// // // //     public static void Main(String[] ags)
// // // //     {
// // // //         LinkedList<string> studentList = new LinkedList<string>();
// // // //         while (true)
// // // //         {
// // // //             Console.WriteLine("\n LinkedList Operations: ");
// // // //             Console.WriteLine("1. Add Student: ");
// // // //             Console.WriteLine("2. Display Students: ");
// // // //             Console.WriteLine("3. Update Student: ");
// // // //             Console.WriteLine("4. Delete Student by Name: ");
// // // //             Console.WriteLine("5. Clear List: ");
// // // //             Console.WriteLine("6. Exit: ");

// // // //             Console.Write("Enter the chioce (1-6): ");
// // // //             int choice = Convert.ToInt32(Console.ReadLine());
// // // //             switch (choice)
// // // //             {
// // // //                 case 1:
// // // //                     AddStudent(studentList);
// // // //                     break;
// // // //                 case 2:
// // // //                     DisplayStudents(studentList);
// // // //                     break;
// // // //                 case3:
// // // //                     UpdateStudents(studentList);
// // // //                     break;
// // // //                 case 4:
// // // //                     DeleteStudentByName(studentList);
// // // //                     break;
// // // //                 case 5:
// // // //                     ConsoleTraceListener(studentList);
// // // //                     break;
// // // //                 case 6:
// // // //                     Console.WriteLine("Existing...");
// // // //                     return;
// // // //                 default:
// // // //                     Console.WriteLine("Invalid choice. Please enter 1 to 6.");
// // // //                     break;
// // // //             }

// // // //         }
// // // //     }

// // // //     public static void AddStudent(LinkedList<string> studentList)
// // // //     {
// // // //         Console.WriteLine("enter the Student name to add: ");
// // // //         string name=Console.ReadLine();
// // // //         studentList.AddLast(name);
// // // //         Console.WriteLine(name + "added to the List.");
// // // //     }

// // // //     public static void DiaplayStudents(LinkedList<string> studentList)
// // // //     {
// // // //         Console.WriteLine("Students in the List: ");
// // // //         foreach(string student in studentList)
// // // //         {
// // // //             Console.WriteLine(student);
// // // //         }
// // // //     }

// // // //     public static void UpdateStudents(LinkedList<string> studentList)
// // // //     {
// // // //         Consle.WriteLine("enter the current student name to update: ");
// // // //         string oldName = Console.ReadLine();
// // // //         LinkedListNode<string> node = studentList.Find(oldName);
// // // //         if (!node.Equals(null))
// // // //         {
// // // //             Console.WriteLine("enter the new student name: ");
// // // //             string newname = Console.ReadLine();
// // // //             node.Value = newname;
// // // //             Console.WriteLine(oldName + " updated to " + newname + ".");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine(oldName + " not found in the list.");
// // // //         }
// // // //     }
// // // //     public static void DeleteStudentByName(LinkedList<string> studentList)
// // // //     {
// // // //         Console.WriteLine("enter the student name to delete: ");
// // // //         string name = Console.ReadLine();
// // // //         if (studentList.Remove(name))
// // // //         {
// // // //             Console.WriteLine(name + " removed from the list.");
// // // //         }
// // // //         else
// // // //         {
// // // //             Console.WriteLine(name + " not found in the list.");
// // // //         }
// // // //     }
// // // //     public static void ClearList(LinkedList<string> studentList)
// // // //     {
// // // //         studentList.Clear();
// // // //         Console.WriteLine("The list has been cleared.");
// // // //     }

// // // // }







// // // using System;
// // // using System.Collections.Generic;

// // // public class Program
// // // {
// // //     public static void Main(string[] args)
// // //     {
// // //         HashSet<string> stringSet = new HashSet<string>();

// // //         while (true)
// // //         {
// // //             Console.WriteLine("\nChoose an operation:");
// // //             Console.WriteLine("1: Create (Add a new string)");
// // //             Console.WriteLine("2: Read (Display all strings)");
// // //             Console.WriteLine("3: Update (Update an existing string)");
// // //             Console.WriteLine("4: Delete (Remove a string)");
// // //             Console.WriteLine("5: Exit");

// // //             Console.Write("Enter your choice: ");
// // //             int choice = Convert.ToInt32(Console.ReadLine());

// // //             switch (choice)
// // //             {
// // //                 case 1:
// // //                     AddString(stringSet);
// // //                     break;

// // //                 case 2:
// // //                     DisplayStrings(stringSet);
// // //                     break;

// // //                 case 3:
// // //                     UpdateString(stringSet);
// // //                     break;

// // //                 case 4:
// // //                     DeleteString(stringSet);
// // //                     break;

// // //                 case 5:
// // //                     Console.WriteLine("Exiting...");
// // //                     return;

// // //                 default:
// // //                     Console.WriteLine("Invalid choice. Please enter between 1 and 5.");
// // //                     break;
// // //             }
// // //         }
// // //     }

// // //     public static void AddString(HashSet<string> stringSet)
// // //     {
// // //         Console.Write("Enter the string to add: ");
// // //         string input = Console.ReadLine();

// // //         if (stringSet.Add(input))
// // //         {
// // //             Console.WriteLine("'" + input + "' has been added.");
// // //         }
// // //         else
// // //         {
// // //             Console.WriteLine("'" + input + "' already exists in the set.");
// // //         }
// // //     }

// // //     public static void DisplayStrings(HashSet<string> stringSet)
// // //     {
// // //         Console.WriteLine("Current items in the set:");
// // //         foreach (string item in stringSet)
// // //         {
// // //             Console.WriteLine(item);
// // //         }
// // //     }

// // //     public static void UpdateString(HashSet<string> stringSet)
// // //     {
// // //         Console.Write("Enter the string to update: ");
// // //         string oldValue = Console.ReadLine();

// // //         if (stringSet.Contains(oldValue))
// // //         {
// // //             Console.Write("Enter the new string: ");
// // //             string newValue = Console.ReadLine();

// // //             if (stringSet.Contains(newValue))
// // //             {
// // //                 Console.WriteLine("Update failed. '" + newValue + "' already exists in the set.");
// // //             }
// // //             else
// // //             {
// // //                 stringSet.Remove(oldValue);
// // //                 stringSet.Add(newValue);
// // //                 Console.WriteLine("'" + oldValue + "' has been updated to '" + newValue + "'.");
// // //             }
// // //         }
// // //         else
// // //         {
// // //             Console.WriteLine("'" + oldValue + "' does not exist in the set.");
// // //         }
// // //     }

// // //     public static void DeleteString(HashSet<string> stringSet)
// // //     {
// // //         Console.Write("Enter the string to delete: ");
// // //         string value = Console.ReadLine();

// // //         if (stringSet.Remove(value))
// // //         {
// // //             Console.WriteLine("'" + value + "' has been removed.");
// // //         }
// // //         else
// // //         {
// // //             Console.WriteLine("'" + value + "' does not exist in the set.");
// // //         }
// // //     }
// // // }





// // // using System;
// // // using System.Collections.Generic;

// // // public class Program
// // // {
// // //     public static void Main(string[] args)
// // //     {
// // //         // Read input
// // //         string input = Console.ReadLine();

// // //         // Parse integers
// // //         List<int> numbers = ParseIntegers(input);

// // //         // Get sorted odd numbers
// // //         List<int> oddNumbers = GetOddNumbers(numbers);

// // //         // Output result
// // //         if (oddNumbers.Count > 0)
// // //         {
// // //             Console.WriteLine(string.Join(" ", oddNumbers));
// // //         }
// // //     }

// // //     private static List<int> ParseIntegers(string input)
// // //     {
// // //         List<int> numbers = new List<int>();

// // //         if (string.IsNullOrWhiteSpace(input))
// // //             return numbers;

// // //         string[] tokens = input.Split(' ');

// // //         foreach (string token in tokens)
// // //         {
// // //             int value;
// // //             if (int.TryParse(token, out value))
// // //             {
// // //                 numbers.Add(value);
// // //             }
// // //         }

// // //         return numbers;
// // //     }

// // //     private static List<int> GetOddNumbers(List<int> numbers)
// // //     {
// // //         List<int> odds = new List<int>();

// // //         foreach (int num in numbers)
// // //         {
// // //             if (num % 2 != 0)
// // //             {
// // //                 odds.Add(num);
// // //             }
// // //         }

// // //         odds.Sort(); // ascending order

// // //         return odds;
// // //     }
// // // }






// // using System;
// // using System.Collections.Generic;

// // public class Program
// // {
// //     public static void Main(string[] args)
// //     {
// //         // Read input
// //         string input = Console.ReadLine();

// //         if (string.IsNullOrWhiteSpace(input))
// //             return;

// //         // Split input into strings
// //         string[] words = input.Split(' ');

// //         // Convert to list
// //         List<string> list = new List<string>(words);

// //         // Stable sort by length in descending order
// //         // Using LINQ-like approach manually to preserve order for same length
// //         list = StableSortByLengthDescending(list);

// //         // Output result
// //         Console.WriteLine(string.Join(" ", list));
// //     }

// //     public static List<string> StableSortByLengthDescending(List<string> list)
// //     {
// //         // Attach original index to preserve stability
// //         List<Tuple<string, int>> temp = new List<Tuple<string, int>>();

// //         for (int i = 0; i < list.Count; i++)
// //         {
// //             temp.Add(new Tuple<string, int>(list[i], i));
// //         }

// //         // Sort: primary = length descending, secondary = original index ascending
// //         temp.Sort((a, b) =>
// //         {
// //             int lenCompare = b.Item1.Length.CompareTo(a.Item1.Length);
// //             if (lenCompare != 0)
// //                 return lenCompare;

// //             return a.Item2.CompareTo(b.Item2); // preserve original order
// //         });

// //         // Extract sorted strings
// //         List<string> result = new List<string>();
// //         foreach (var item in temp)
// //         {
// //             result.Add(item.Item1);
// //         }

// //         return result;
// //     }
// // }







// using System;
// using System.Collections.Generic;

// public class Program
// {
//     public static void Main(string[] args)
//     {
//         string input = Console.ReadLine();

//         if (string.IsNullOrWhiteSpace(input))
//         {
//             Console.WriteLine("Invalid input");
//             return;
//         }

//         string[] tokens = input.Split(' ');
//         List<int> numbers = new List<int>();

//         // Validate and parse
//         foreach (string token in tokens)
//         {
//             int value;
//             if (!int.TryParse(token, out value))
//             {
//                 Console.WriteLine("Invalid input");
//                 return;
//             }
//             numbers.Add(value);
//         }

//         // Square each number
//         List<int> squared = new List<int>();
//         foreach (int num in numbers)
//         {
//             squared.Add(num * num);
//         }

//         // Sort in ascending order
//         squared.Sort();

//         // Output result
//         Console.WriteLine(string.Join(" ", squared));
//     }
// }






