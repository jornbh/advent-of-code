$contents = cat ".\resources\input-long.txt"
$candidates = $contents | sort-object | group-object | sort-object Count



echo "3 Least common "
$candidates | select-object -first 3

echo "3 Most common "
$candidates | select-object -last 3




echo "Task 1 "
700 * 798 * 661

echo "Task 2 "
713*945*667
