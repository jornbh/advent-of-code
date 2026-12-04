Console.WriteLine("Hello, World!");


var file_path = "resources/input-long.txt";
// Brute force read everything
string[] contents = System.IO.File.ReadAllLines(file_path);


string line = contents[0];


//char[] wp_cycle = "roygbv".ToCharArray(); // This was not my idea
var wp_cycle = "roygbv".ToArray(); // This or a ToList would have been my idea
int counter = 0;

// The malicious case repeats the same character, then it does the most evil jump. (WHich is just one worse than repeating the same character if all are represented)

var malicious_cycle = wp_cycle
    .Skip(1) // The first element should still be at the start
    .Reverse()
    .Prepend(wp_cycle[0])
    .ToList()
    ;

// It is easier to just reorder all of the line to recompute everything for this task.
// A better solution would just calcualte all of these values instead. But this is easier
List<char> new_line  = line
.OrderBy(el => malicious_cycle.IndexOf(el)) // Sort by the malicious cycle
.ToList()
;

Console.WriteLine($"New Line {new_line} ");




//var line =

foreach (char wp in new_line)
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

