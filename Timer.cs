using System;
using System.Diagnostics;
public class Timer
{
    public static void TimeSort(string name, Action<int[]> sortMethod, int[] original)
    {
        int[] copy = new int[original.Length];
        for (int i = 0; i < original.Length; i++)
        {
            copy[i] = original[i];
        }

        Stopwatch sw = Stopwatch.StartNew();
        sortMethod(copy);
        sw.Stop();

        Console.WriteLine(name + " => " + sw.Elapsed.TotalSeconds.ToString("F6") + " секунд");
    }

}