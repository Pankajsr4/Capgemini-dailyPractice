using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;


class Program
{
    public static void Main(String[] args)
    {

        //string Collections.

        //data source
        // String[] names = {"Bill", "Steve", "James", "Elon"};

        //Write the querry 
        //IEnumerable<string names;
        // var name= from s in names
        //             where s.Contains('e')
        //             select s;

        //Method Syntax.
        // var name=names.Where(s=>s.Containts('a'));
        //Execute the querry.






        // IList <Students> stdList = new List<Students>()
        // {
        //     new Student() {StudentID=1, StudentName="John", Age=13},
        //     new Student() {StudentID=2, StudentName="Main", Age=18},
        //     new Student() {StudentID=3, StudentName="Bill", Age=20},
        //     new Student() {StudentID=4, StudentName="Ram", Age=26},
        //     new Student() {StudentID=5, StudentName="Ron", Age=21}


        // };
        // var students = from s in stdList
        //                 where s.Age>12 && s.Age<20
        //                 select s;
        // var studentss = stdList.Where(s=>s.Age>12 && s.Age<20);
        // Console.WriteLine("Following Studnts are teenagers: ");
                
        // foreach(string stud in studentss)
        // {
        //     Console.WriteLine($"Id: {stud.StudentID}, Name:{stud.StudentName}, Age: {stud.StudentAge}.");
        // }



        //Data sourece {Employee.cs}
        

        var employees = new Employee();

        employees.Rows.Add(1, "Pankaj1", 10, "Cse", 5000000);
        employees.Rows.Add(2, "Pankaj2", 20, "finance", 500);
        employees.Rows.Add(3, "Pankaj3", 30, "IT", 50000);
        employees.Rows.Add(4, "Pankaj4", 40, "HR", 50);

        var query =
            from employee in employees.AsEnumerable()
            where employee.Field<string>("Department") == "IT"
            orderby employee.Field<int>("Salary")   // Salary, not salary
            select new
            {
                Id = employee.Field<int>("Id"),
                Name = employee.Field<string>("Name"),
                Age = employee.Field<int>("Age"),
                Department = employee.Field<string>("Department"),
                Salary = employee.Field<int>("Salary")
            };

        foreach (var item in query)
        {
            Console.WriteLine(
                "Id: {0}, Name: {1}, Age: {2}, Department: {3}, Salary: {4}",
                item.Id, item.Name, item.Age, item.Department, item.Salary
            );
        }


    }
}