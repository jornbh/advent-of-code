// A C# Implementation of day 1 of advent of code


Console.WriteLine("Hello, World!");

var file_path = "resources/input-long.txt";
// Brute force read everything
string[] contents = System.IO.File.ReadAllLines(file_path);


Console.WriteLine($"{string.Join("\n", contents)}");



var three_smallest= contents.GroupBy(el => int.Parse(el))
 .OrderBy(g => g.Count())
 .Select(g => (g.Key))
 .Take(3);
var three_largest= contents.GroupBy(el => int.Parse(el))
 .OrderByDescending(g => g.Count())
 .Select(g => (g.Key))
 .Take(3);


var  largest_prod = three_largest.Aggregate(1, (a, b) => a * b);
var  smallest_prod = three_smallest.Aggregate(1, (a, b) => a * b);

Console.WriteLine($"The product of the three largest numbers is: {largest_prod}");
Console.WriteLine($"The product of the three smallest numbers is: {smallest_prod}");
