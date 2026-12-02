namespace AdventOfCode2026.Src
{
    internal class Day02 : IAoC
    {
        public void Part1(IAoC aoc)
        {
            /*
             * r - red
             * o - orange
             * y - yellow
             * g - green
             * b - blue
             * v - violet
            */

            char[] instructions = aoc.GetContent()[0].ToCharArray();

            char position = 'r';
            int steps = 0;

            for (int i = 0; i < instructions.Length; ++i)
            {
                switch (position)
                {
                    case 'r':
                        switch (instructions[i])
                        {
                            case 'o':
                                steps += 1;
                                break;
                            case 'y':
                                steps += 2;
                                break;
                            case 'g':
                                steps += 3;
                                break;
                            case 'b':
                                steps += 4;
                                break;
                            case 'v':
                                steps += 5;
                                break;
                            case 'r':
                                steps += 6;
                                break;
                        }
                        break;
                    case 'o':
                        switch (instructions[i])
                        {
                            case 'y':
                                steps += 1;
                                break;
                            case 'g':
                                steps += 2;
                                break;
                            case 'b':
                                steps += 3;
                                break;
                            case 'v':
                                steps += 4;
                                break;
                            case 'r':
                                steps += 5;
                                break;
                            case 'o':
                                steps += 6;
                                break;
                        }
                        break;
                    case 'y':
                        switch (instructions[i])
                        {
                            case 'g':
                                steps += 1;
                                break;
                            case 'b':
                                steps += 2;
                                break;
                            case 'v':
                                steps += 3;
                                break;
                            case 'r':
                                steps += 4;
                                break;
                            case 'o':
                                steps += 5;
                                break;
                            case 'y':
                                steps += 6;
                                break;
                        }
                        break;
                    case 'g':
                        switch (instructions[i])
                        {
                            case 'b':
                                steps += 1;
                                break;
                            case 'v':
                                steps += 2;
                                break;
                            case 'r':
                                steps += 3;
                                break;
                            case 'o':
                                steps += 4;
                                break;
                            case 'y':
                                steps += 5;
                                break;
                            case 'g':
                                steps += 6;
                                break;
                        }
                        break;
                    case 'b':
                        switch (instructions[i])
                        {
                            case 'v':
                                steps += 1;
                                break;
                            case 'r':
                                steps += 2;
                                break;
                            case 'o':
                                steps += 3;
                                break;
                            case 'y':
                                steps += 4;
                                break;
                            case 'g':
                                steps += 5;
                                break;
                            case 'b':
                                steps += 6;
                                break;
                        }
                        break;
                    case 'v':
                        switch (instructions[i])
                        {
                            case 'r':
                                steps += 1;
                                break;
                            case 'o':
                                steps += 2;
                                break;
                            case 'y':
                                steps += 3;
                                break;
                            case 'g':
                                steps += 4;
                                break;
                            case 'b':
                                steps += 5;
                                break;
                            case 'v':
                                steps += 6;
                                break;
                        }
                        break;
                }
                position = instructions[i];
            }

            Console.WriteLine($"Total steps: {steps}");
        }

        public void Part2(IAoC aoc)
        {
            string instructions = aoc.GetContent()[0];
            Console.WriteLine("Total: " + (instructions.Length * 6 - 5));
        }
    }
}
