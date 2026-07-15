Console.Write("Input the number of elements to be stored in the array: ");
int size = Convert.ToInt32(Console.ReadLine());

int[] numbers = new int[size];
int sum = 0;

Console.WriteLine($"Input {size} elements in the array:");

for (int i = 0; i < size; i++)
{
    Console.Write($"element - {i} : ");
    numbers[i] = Convert.ToInt32(Console.ReadLine());
    sum += numbers[i];
}

Console.WriteLine();
Console.WriteLine($"The sum of all elements stored in the array is: {sum}"); 
