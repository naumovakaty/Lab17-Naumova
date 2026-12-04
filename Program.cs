Сумма: 350 Console.WriteLine($"Сумма: {GetSum(scores)}");
Минимум: 40 Console.WriteLine($"Минимум: {GetMin(scores)}");
Максимум: 90 Console.WriteLine($"Максимум: {GetMax(scores)}");
Количество 50+: 4 Console.WriteLine($"Количество: {count 50 Plus(scores)}");
Первый индекс 80: 1 Console.WriteLine($"Первый индекс: {GetFirstIndex(scores, 80)}");


// Вычисление суммы
static int GetSum(int[] array)
{
    int sum = 0;
    for (int i = 0; i < array.Length; i++)
    {
        sum += array[i];
    }
    return sum;
}

// Минимальный
static int GetMin(int[] array)
{
    int min = array[0];
    for (int i = 1; i < array.Length; i++)
    {
        if (array[i] < min)
        {
            min = array[i];
        }
    }
    return min;
}

// Максимум
static int GetMax(int[] array)
{
    int max = array[0];
    for (int i = 1; i < array.Length; i++)
    {
        if (array[i] > max)
        {
            max = array[i];
        }
    }
    return max;
}

// Подсчёт количества
static int Count50Plus(int[] array)
{
    int count = 0;
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] >= 50)
        {
            count++;
        }
    }
    return count;
}