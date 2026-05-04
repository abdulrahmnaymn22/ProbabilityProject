using System;
using System.Linq;

class Program

{
    static void Main()
    {
        double[] data = {
            115,182,191,31,196,1099,5,172,10,179,
            83,21,20,21,186,177,195,193,188,199,
            62,109,105,183,110
        };

        Array.Sort(data);
        int n = data.Length;

        double mean = data.Average();
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
        double stdDev = Math.Sqrt(variance);

        double median = Percentile(data, 50);
        double q1 = Percentile(data, 25);
        double q3 = Percentile(data, 75);
        double iqr = q3 - q1;

        double range = data[n - 1] - data[0];

        Console.WriteLine("===== Statistical Measures =====\n");

        Console.WriteLine($"Mean = {mean:F2}");
        Console.WriteLine($"Mode = {Mode(data)}");
        Console.WriteLine($"Median = {median:F2}");
        Console.WriteLine($"Variance = {variance:F2}");
        Console.WriteLine($"P20 = {Percentile(data, 20):F2}");
        Console.WriteLine($"P50 = {median:F2}");
        Console.WriteLine($"Q1 = {q1:F2}");
        Console.WriteLine($"Q2 = {median:F2}");
        Console.WriteLine($"Q3 = {q3:F2}");
        Console.WriteLine($"Range = {range:F2}");
        Console.WriteLine($"IQR = {iqr:F2}");
        Console.WriteLine($"Std Dev = {stdDev:F2}");
        Console.WriteLine($"Sum of Deviations = {data.Sum(x => x - mean):F2}");

        Console.WriteLine("\n===== Outliers =====\n");

        double lower = q1 - 1.5 * iqr;
        double upper = q3 + 1.5 * iqr;

        Console.WriteLine($"Lower = {lower:F2}");
        Console.WriteLine($"Upper = {upper:F2}\n");

        foreach (var x in data)
        {
            if (x < lower || x > upper)
                Console.WriteLine($"{x} -> OUTLIER");
            else
                Console.WriteLine($"{x} -> Normal");
        }
        Console.ReadKey();
    }

    static double Percentile(double[] sorted, double p)
    {
        double index = (p / 100.0) * (sorted.Length - 1);
        int lower = (int)index;
        int upper = lower + 1;

        if (upper >= sorted.Length)
            return sorted[lower];

        return sorted[lower] + (index - lower) * (sorted[upper] - sorted[lower]);
    }

    static double Mode(double[] data)
    {
        return data.GroupBy(x => x)
                   .OrderByDescending(g => g.Count())
                   .First().Key;
    }
}
