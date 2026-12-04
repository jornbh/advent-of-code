Console.WriteLine("Hello, World!");


var file_path = "resources/input-long.txt";
// Brute force read everything
string[] contents = System.IO.File.ReadAllLines(file_path);


var line = contents[0];


//char[] wp_cycle = "roygbv".ToCharArray(); // This was not my idea
var wp_cycle = "roygbv".ToArray(); // This or a ToList would have been my idea
int counter = 0;



foreach (char wp in line)
{
    var delta_counter = 1;
    counter++;
    while (wp_cycle[counter % wp_cycle.Length] != wp)
    {
        counter++;
        delta_counter ++;
    }

    Console.WriteLine( $"Delta Counter {delta_counter} ");

}

Console.WriteLine($"Counter {counter} ");

