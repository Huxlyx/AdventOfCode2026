namespace AdventOfCode2026.Src
{
    internal static class AoCUtil
    {
        internal static long LCMOfArray(int[] numbers)
        {
            long result = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                /* GCD */
                long a = result;
                long b = numbers[i];
                while (b != 0)
                {
                    long temp = b;
                    b = a % b;
                    a = temp;
                }

                result = result * numbers[i] / a;
            }

            return result;
        }

        internal static void PrintGrid(char[][] grid)
        {
            Console.WriteLine();
            foreach (char[] line in grid)
            {
                foreach (char c in line)
                {
                    Console.Write(c);
                }
                Console.WriteLine();
            }
        }

        internal static void Flood(char[][] map, (int y, int x) next, char floodChar = ' ', int steps = 0)
        {
            if (next.y < 0 || next.x < 0 || next.y >= map.Length || next.x >= map[0].Length)
            {
                return;
            }
            ++steps;

            if (map[next.y][next.x] == floodChar)
            {
                map[next.y][next.x] = '#';
                Flood(map, (next.y, next.x - 1), floodChar, ++steps);
                Flood(map, (next.y, next.x + 1), floodChar, ++steps);
                Flood(map, (next.y + 1, next.x), floodChar, ++steps);
                Flood(map, (next.y - 1, next.x), floodChar, ++steps);
            }
        }

        internal static void Flood2(char[][] map, (int y, int x) next, char floodChar = ' ')
        {

            Queue<(int y, int x)> toFlood = new();
            toFlood.Enqueue(next);

            while (toFlood.Count > 0)
            {
                (int y, int x) current = toFlood.Dequeue();
                if (current.y < 0 || current.x < 0 || current.y >= map.Length || current.x >= map[0].Length)
                {
                    continue;
                }
                if (map[current.y][current.x] == floodChar)
                {
                    map[current.y][current.x] = '#';
                    toFlood.Enqueue((current.y, current.x - 1));
                    toFlood.Enqueue((current.y, current.x + 1));
                    toFlood.Enqueue((current.y + 1, current.x));
                    toFlood.Enqueue((current.y - 1, current.x));
                }
            }
        }
    }
}
