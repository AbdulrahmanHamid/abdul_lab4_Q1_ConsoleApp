using lab4_Q1_ClassLibraryProjects; // This imports the custom NuGet package!

Console.WriteLine("Testing StringExtensions NuGet Package by Abdulrahman");

string test1 = "Hello";
string test2 = "apple";

Console.WriteLine($"Does '{test1}' start with uppercase? : {test1.StartsWithUpperCase()}");
Console.WriteLine($"Does '{test2}' start with uppercase? : {test2.StartsWithUpperCase()}");

Console.ReadLine();
