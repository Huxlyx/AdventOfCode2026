namespace AdventOfCode2026.Src
{
    internal class Day01 : IAoC
    {
        public void Part1(IAoC aoc)
        {
            string[] content = aoc.GetContent();

            Dictionary<int, int> map = new();

            foreach (string line in content)
            {
                int value = int.Parse(line);

                if (map.TryGetValue(value, out int value2))
                {
                    map[value] = ++value2;
                }
                else
                {
                    map[value] = 1;
                }
            }

            var orderedItems = map.OrderByDescending(x => x.Value).ToList();

            Console.WriteLine($"Most common values: {orderedItems[0].Key * orderedItems[1].Key * orderedItems[2].Key}");

        }

        public void Part2(IAoC aoc)
        {
            string[] content = aoc.GetContent();

            Dictionary<int, int> map = new();

            foreach (string line in content)
            {
                int value = int.Parse(line);

                if (map.TryGetValue(value, out int value2))
                {
                    map[value] = ++value2;
                }
                else
                {
                    map[value] = 1;
                }
            }
            var orderedItems = map.OrderBy(x => x.Value).ToList();

            Console.WriteLine($"Least common values: {orderedItems[0].Key * orderedItems[1].Key * orderedItems[2].Key}");
        }
    }
}
