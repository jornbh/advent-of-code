Console.WriteLine("Hello, World!");

file_path = "resources/input-short.txt"
System.IO.File.ReadAllLines(file_path)

byte[] buffer = new byte[10000];
var contents = file_handle.Read();

Console.WriteLine(contents);

