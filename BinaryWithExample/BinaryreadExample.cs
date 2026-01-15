// using System;
// using System.IO;
// class BinaryReadExample
// {
//     static void Main()
//     {
//         string filePath = "employee.dat";
//         using (FileStream fs = new FileStream(filePath, FileMode.Open))
//         using (BinaryReader reader = new BinaryReader(fs))
//         {
//             int id = reader.ReadInt32();
//             string name = reader.ReadString();
//             bool isActive = reader.ReadBoolean();

//             Console.WriteLine($"Id = {id}");
//             Console.WriteLine($"Name = {name}");
//             Console.WriteLine($"Active Status = {isActive}");
//         } 
//     }
// }