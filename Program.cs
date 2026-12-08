int[] numbers = { 60, 80, 40, 80, 90 };
// Вычисление суммы
int SumArray(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}
Console.WriteLine(SumArray(numbers));
Console.WriteLine();
int SunArray(int[] numbers)
{
    int sum = 0; //было numbers[0]
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}
Console.WriteLine(SumArray(new int[] { 5, -2, 7 }));
Console.WriteLine();
//Подсчет элементов
int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;
    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++; 
        }
    }
    return count;
}
Console.WriteLine(CountAtLeast(numbers, 50));
Console.WriteLine();
//Найдите ошибку
int CountAtLeast1(int[] numbers, int limit)
 {
    int count = 0;
    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++; //было +=number
        }
    }
    return count;
}
Console.WriteLine(CountAtLeast1(new int[] {40, 50, 80}, 50));
Console.WriteLine();

// Минимальный
int FindMin(int[] numbers)
{
    int min = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    return min;
}
Console.WriteLine(FindMin(new int[] { 12, 4, 9 }));
// Максимум
int FindMax(int[] numbers)
{
    int max = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }
    return max;
}
Console.WriteLine(FindMax(numbers));
Console.WriteLine();

// Подсчёт количества
int FindIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}
Console.WriteLine(FindIndex(numbers, 80));
Console.WriteLine(FindIndex(numbers, 100));