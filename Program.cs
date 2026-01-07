using System;
public partial class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов в массиве: ");
        string input = Console.ReadLine();
        int size;

        if (!int.TryParse(input, out size) || size <= 0)
        {
            Console.WriteLine("Неверный ввод. Будет использовано значение по умолчанию: 1000");
            size = 1000;
        }

        int[] original = ArrayGenerator.GenerateRandomArray(size);
        Console.WriteLine($"\nМассив из {size} случайных элементов сгенерирован.\n");

        Console.WriteLine("Время выполнения каждого алгоритма сортировки:\n");

        Timer.TimeSort("Bubble Sort", SortAlgorithms.BubbleSort, original);
        Timer.TimeSort("Quick Sort", SortAlgorithms.QuickSort, original);
        Timer.TimeSort("Insertion Sort", SortAlgorithms.InsertionSort, original);
        Timer.TimeSort("Shell Sort", SortAlgorithms.ShellSort, original);
        Timer.TimeSort("Selection Sort", SortAlgorithms.SelectionSort, original);
    }
}
