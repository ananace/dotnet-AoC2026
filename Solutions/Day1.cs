namespace AoC2026.Solutions;

[Solution(1)]
public class Day1 : ISolution
{
  List<(int,int)> bins = new List<(int,int)>();

  public void Load(string file) {
    var numbers = File.ReadAllLines(file)
      .Select(l => int.Parse(l))
      .ToList();

    bins = numbers
      .GroupBy(n => n)
      .Select(kv => (kv.Key, kv.Count()))
      .OrderBy(p => p.Item2)
      .ToList();
  }

  public void Part1() {
    var threeLargest = ((IEnumerable<(int,int)>)bins)
      .Reverse()
      .Take(3)
      .Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1))
      .Item1;

    Console.WriteLine($"Part 1: {threeLargest}");
  }

  public void Part2() {
    var threeSmallest = bins
      .Take(3)
      .Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1))
      .Item1;

    Console.WriteLine($"Part 2: {threeSmallest}");
  }
}
