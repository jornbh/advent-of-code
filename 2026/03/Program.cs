using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
var file_path = "C:\\Users\\jorn4\\Documents\\code\\other\\temp\\advent-of-code\\2026\\03\\input-long.txt";

string[] contents = System.IO.File.ReadAllLines(file_path);


var height =contents.Length;
var width = contents[0].Length;



var counter  = 0;
for (int i = 0; i < height; i++)
{
    for (int j = 0; j < width; j++)
    {

        if (contents[i][j] == '#')
        {
            int square_limit;

            if (height - i > width - j)
            {
                square_limit = width - j;
            }
            else
            {
                square_limit = height - i;
            }

            for (int square_size = 1; square_size < square_limit; square_size++)
            {
                //Console.Write(contents[i][j]);

                var is_square = (
                contents[i][j] == '#' &&
                    contents[i + square_size][j] == '#' &&
                    contents[i + square_size][j + square_size] == '#' &&
                    contents[i][j + square_size] == '#'
                    );

                if (is_square)
                {
                    counter++;
                }

            }
        }
    }
}
Console.WriteLine(counter);
