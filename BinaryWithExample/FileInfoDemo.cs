using System;
using System.IO;
class FileInfoDemo
{
    static void Main()
    {
        // string path = @"MyTestFile.txt";
        // FileInfo f1=new FileInfo(path);
        // File.Create(path);
        // {
        //     Console.WriteLine("MyTestFile has been created successfully.");
        // }


        // FileInfo fi = new FileInfo(@"MyTestFilecreatetext2.txt");
        // fi.Delete();
        // Console.WriteLine("File has been deleted.");


        // string path = @"MyTestFile.txt";
        // string path2 =@"NewFile.txt";
        // FileInfo fi1=new FileInfo(path);
        // FileInfo fi2=new FileInfo(path2);
        // fi1.CopyTo(path2);
        // Console.WriteLine("{0} was copied to {1}. ",path, path2);

        // string path = @"Data1\NewFile1.txt";
        // string path2 = @"Data2\NewFile.txt";

        // FileInfo fi = new FileInfo(path);
        // FileInfo fi2 = new FileInfo(path2);
        // fi.MoveTo(path2);
        // Console.WriteLine("{0} was moved to {1}. ", path, path2);

        // FileInfo fi = new FileInfo(@"Data1\NewFile1.txt");
        // StreamWriter sw = fi.AppendText();
        // sw.WriteLine("This ");
        // sw.WriteLine("is Extra ");
        // sw.WriteLine("Text.");
        // Console.WriteLine("File has been Appended.");
        // sw.Close();


        // FileInfo fi = new FileInfo(@"Data1\NewFile.txt");
        // StreamReader sr = fi.OpenText();
        // string s= "";
        // while ((s = sr.ReadLine()) != null)
        // {
        //     Console.WriteLine(s);
        // }

        FileInfo fi = new FileInfo(@"MyTestFile.txt");
        Console.WriteLine("File Name: " + fi.Name);
        Console.WriteLine("File creation time is {0} ", fi.CreationTime.ToLongTimeString());
        Console.WriteLine("File Last Access Time is {0} ", fi.LastAccessTime.ToLongDateString());
        Console.WriteLine("File Length is {0} ", fi.Length.ToString()+ "Bytes");
        Console.WriteLine("File extension is {0} ", fi.Extension);
        Console.WriteLine("File exist is {0} ", fi.Exists);



    }
}