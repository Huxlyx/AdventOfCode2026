using AdventOfCode2026.Src;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = new();
            sw.Start();
            var aoc = new Day01();
            aoc.Part2(aoc);
            Console.WriteLine("Done after " + sw.Elapsed);
        }
    }
}
