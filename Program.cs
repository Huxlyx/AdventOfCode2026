using AdventOfCode2026.Src;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = new();
            var aoc = new Day02();
            sw.Start();
            aoc.Part1(aoc);
            Console.WriteLine("Done after " + sw.Elapsed);
            sw.Restart();
            aoc.Part2(aoc);
            Console.WriteLine("Done after " + sw.Elapsed);
        }
    }
}
