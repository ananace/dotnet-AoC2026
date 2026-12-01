namespace AoC2026.Solutions;

[Solution(1)]
public class Day1 : ISolution
{
  List<int> numbers = new List<int>();
  public void Load(string file) {
    numbers = File.ReadAllLines(file).Select(l => int.Parse(l)).ToList();
  }

  public void Part1() {
    var ordered = numbers.GroupBy(n => n);
    var threeLargest = new List<(int,int)>();

    foreach (var kv in ordered)
    {
      var count = kv.Count();
      threeLargest.Add((kv.Key,count));
      if (threeLargest.Count > 3)
      {
        var smallest = threeLargest.Min(v => v.Item2);
        var idx = threeLargest.FindIndex(v => v.Item2 == smallest);
        threeLargest.RemoveAt(idx);
      }
    }

    Console.WriteLine("Three largest;");
    foreach (var num in threeLargest)
      Console.WriteLine(num);

    Console.WriteLine($"Part 1: {threeLargest.Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1))}");
  }

  public void Part2() {
    var ordered = numbers.GroupBy(n => n);
    var threeSmallest = new List<(int,int)>();

    foreach (var kv in ordered)
    {
      var count = kv.Count();
      threeSmallest.Add((kv.Key,count));
      if (threeSmallest.Count > 3)
      {
        var largest = threeSmallest.Max(v => v.Item2);
        var idx = threeSmallest.FindIndex(v => v.Item2 == largest);
        threeSmallest.RemoveAt(idx);
      }
    }

    Console.WriteLine("Three smallest;");
    foreach (var num in threeSmallest)
      Console.WriteLine(num);

    Console.WriteLine($"Part 1: {threeSmallest.Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1))}");
  }
}
