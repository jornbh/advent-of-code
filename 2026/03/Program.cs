using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
var file_path = "C:\\Users\\jorn4\\Documents\\code\\other\\temp\\advent-of-code\\2026\\03\\input-long2.txt";

string[] contents = System.IO.File.ReadAllLines(file_path);


var height =contents.Length;
var width = contents[0].Length;




// the grid grows downwards and rightwards


var counter  = 0;
for (int i = 0; i < height; i++)
{
    for (int j = 0; j < width; j++)
    {

        if (contents[i][j] == '#')
        {
            int square_limit = height; // Assuming height and width are the same

            // if (height - i > width - j)
            // {
            //     square_limit = width - j;
            // }
            // else
            // {
            //     square_limit = height - i;
            // }

            for (int square_size = 1; square_size < square_limit; square_size++)
            {
                //Console.Write(contents[i][j]);

              // This will only do the downwards slope
              for (int rotation_displacement = 0 ; rotation_displacement  < square_size ; ++rotation_displacement ) {

                    var p1_unrotated = (i,j) ;
                    var p2_unrotated = (i + square_size,j) ;
                    var p4_unrotated = (i,j + square_size) ;



                    var p1 = p1_unrotated;
                    var p2 = (p2_unrotated.Item1 - rotation_displacement, p2_unrotated.Item2 + rotation_displacement);
                    var p4 = (p4_unrotated.Item1 - rotation_displacement, p4_unrotated.Item2 - rotation_displacement );

                    // var p3 = p1 + (p2 - p1) + (p4 - p1) ; // The distance is the sum of the two edges

                    var p3_item_1   = p2.Item1 + p4.Item1  - p1.Item1;
                    var p3_item_2   = p2.Item2 + p4.Item2  - p1.Item2;

                    var p3 = (p3_item_1, p3_item_2);


                    (int,int)[] points = [p1,p2,p3,p4];
                    var outside_grid = false;
                    var matching_points = 0 ;
                    foreach (var point in points) {
                      if (point.Item1 >= height ||  point.Item2 >= width || point.Item1 < 0 ||  point.Item2 < 0){
                        outside_grid = true ;
                        break;
                      }


                      if (contents[point.Item1][point.Item2] == '#' ) {
                        matching_points ++ ;
                      }


                    }
                    if (outside_grid) {  // No need to check this rotation
                      continue;
                    }
                    if (matching_points == 4 ){
                    counter ++ ;
                    }
              }



            }
        }
    }
}
Console.WriteLine(counter);
