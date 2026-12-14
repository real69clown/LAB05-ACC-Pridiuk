using System;
using System.Diagnostics;

class Program
{
    static byte[] data = new byte[64 * 1024 * 1024];
    static int accesses = 50_000_000;

    static void Main()
    {
        Console.WriteLine($"Размер массива: {data.Length / 1024 / 1024} МБ");
        Console.WriteLine($"Обращений: {accesses:N0}");
        Console.WriteLine();

        int[] steps = { 1, 2, 4, 8, 16, 32, 64 };

        for (int i = 0; i < steps.Length; i++)
        {
            Console.WriteLine($"Шаг {steps[i]}: {RunTest(steps[i]):F0} мс");
        }
    }

    static double RunTest(int step)
    {
        long sum = 0;
        int mask = data.Length - 1;
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < accesses; i++)
        {
            int index = (i * step) & mask;
            sum += data[index];
        }

        sw.Stop();

        if (sum < 0)
        {
            Console.WriteLine(sum);
        }

        return sw.Elapsed.TotalMilliseconds;
    }
}