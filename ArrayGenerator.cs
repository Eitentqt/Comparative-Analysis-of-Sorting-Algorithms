using System;
public class ArrayGenerator
{
    static Random rand = new Random();

    public static int[] GenerateRandomArray(int size)

    {
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
        {
            arr[i] = rand.Next(0, 100);
        }
        return arr;
    }

}