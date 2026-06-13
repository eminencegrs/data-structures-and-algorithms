// The Shell Sort algorithm performs h-sorting to sort virtual subarrays
// consisting of elements with a distance (fixed increment) equal to 'h'.
// At the beginning, 'h' is set to a half of the array's length and 
// is divided by 2 in each iteration until it is equal to 1.

int[] array = [-11, 12, 13, -15, -4, -9, -13];

Console.WriteLine("Original array:");
Console.WriteLine(string.Join(", ", array));

for (var h = array.Length / 2; h > 0; h /= 2)
{
    Console.WriteLine($"h = {h}");

    for (var i = h; i < array.Length; i++)
    {
        var j = i;
        var temp = array[i];
        while (j >= h && array[j - h] > temp)
        {
            array[j] = array[j - h];
            j -= h;
        }

        array[j] = temp;
    }
}

Console.WriteLine("Sorted array:");
Console.WriteLine(string.Join(", ", array));
