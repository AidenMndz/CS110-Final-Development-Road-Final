using System;
using System.Diagnostics;
using System.Linq;

const int calls = 2_000_000;
var game = new Delivery(20);
double Run()
{
    double sum = 0;
    for (int i = 0; i < calls; i++)
    {
        var point = game.PodPoint(i % game.ButtonCount);
        sum += point.X + point.Y;
    }
    return sum;
}
double expected = Run();
Run();
var times = new double[7];
for (int sample = 0; sample < times.Length; sample++)
{
    var watch = Stopwatch.StartNew();
    double result = Run();
    watch.Stop();
    if (result != expected) throw new Exception("Non-repeatable checksum");
    times[sample] = watch.Elapsed.TotalMilliseconds;
    Console.WriteLine($"sample {sample + 1}: {times[sample]:F3} ms");
}
Array.Sort(times);
Console.WriteLine($"calls: {calls}; median: {times[3]:F3} ms; checksum: {expected:R}");
Console.WriteLine($"runtime: {Environment.Version}; OS: {System.Runtime.InteropServices.RuntimeInformation.OSDescription}; arch: {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}");
