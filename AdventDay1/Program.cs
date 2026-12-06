namespace AdventDay1;

class AdventDay1
{
    static void Main(string[] args)
    {
        var lines = File.ReadAllLines("./input/day1_small.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
        var nums = lines.Select(int.Parse).ToList();
        var counts = nums.GroupBy(num => num).ToDictionary(group => group.Key, group => group.Count());

        var sortedCounts = counts.OrderBy(count => count.Value);
        var sortedCountsTopThree = sortedCounts.Take(3);
        var total = sortedCountsTopThree.Select(kvp => kvp.Key).Aggregate((a, b) => a * b);

        Console.WriteLine(total);
    }
}
