namespace AdventDay2;

class AdventDay2
{
    static void Main(string[] args)
    {
        //Part1();
        Part2();

        var pattern = "12345";

        pattern = swapIndexes(pattern, 2, 4);
        // Console.WriteLine(pattern);
        // Console.WriteLine(pattern.Substring(1));
        // Console.WriteLine(pattern.Substring(2));
    }

    static void Part1()
    {
        // roygbv roygbv roygbvroygbvroygbvroygbvroygbvroygbv
        var pattern = "roygbv";
        var program = File.ReadAllText("./input/program.txt")[..^1];

        // var program = File.ReadAllLines("./input/program.txt").Take(0);

        var distanceTraveled = 0;
        var currentInd = 0;
        var nextInd = 0;
        foreach (var letter in program)
        {
            // Get next index in the roygbv pattern we need to travel to.
            nextInd = pattern.IndexOf(letter);

            distanceTraveled += calcDistance(pattern, currentInd, nextInd);
            currentInd = nextInd;
            Console.WriteLine(distanceTraveled);
        }
        Console.WriteLine(distanceTraveled);
    }

    static void Part2()
    {
        // roygbv roygbv roygbvroygbvroygbvroygbvroygbvroygbv
        var pattern = "roygbv";
        var program = File.ReadAllText("./input/program.txt")[..^1];

        var distanceTraveled = 0;
        var currentDist = 0;
        var currentPatternInd = 0;
        var nextPatternInd = 0;
        var maxProgramInd = 0;
        for (var ind = 0; ind < program.Count(); ind++)
        {
            var maxDist = 0;
            var maxPatternInd = 0;

            // Try each possible letter and save the one that results in the greatest distance traveled.
            foreach (var letter in program.Substring(ind))
            {
                // Get next index in the roygbv pattern we need to travel to.
                nextPatternInd = pattern.IndexOf(letter);
                currentDist = calcDistance(pattern, currentPatternInd, nextPatternInd);
                if (currentDist > maxDist)
                {
                    maxProgramInd = program.Substring(ind).IndexOf(letter) + ind;
                    maxDist = currentDist;
                    maxPatternInd = nextPatternInd;
                }
            }
            program = swapIndexes(program, ind, maxProgramInd);

            // Whatever the max ind of the pattern was, is the next start
            currentPatternInd = maxPatternInd;
            distanceTraveled += maxDist;
            Console.WriteLine("Max Prog Ind: " + maxProgramInd);
            Console.WriteLine("Max Ind: " + maxPatternInd);
            Console.WriteLine("Cur Ind: " + currentPatternInd);
            Console.WriteLine("Max Dist: " + maxDist);
            Console.WriteLine("New Program: " + program);
            Console.WriteLine(distanceTraveled);
        }
        Console.WriteLine(program);
        Console.WriteLine(distanceTraveled);
    }

    static string swapIndexes(string pattern, int swapInd1, int swapInd2)
    {

        char[] chars = pattern.ToCharArray();
        var temp = chars[swapInd1];
        chars[swapInd1] = chars[swapInd2];
        chars[swapInd2] = temp;
        return new string(chars);
    }

    static int calcDistance(string pattern, int currentInd, int nextInd)
    {
        int distance = 0;
        // If we wrap we need to add the rest of the patter plus the new index
        if (nextInd <= currentInd)
        {
            distance = (pattern.Count() - currentInd) + nextInd;
        }
        // If no wrap was done, do simple differnce
        else
        {
            distance = nextInd - currentInd;
        }
        return distance;
    }
}
