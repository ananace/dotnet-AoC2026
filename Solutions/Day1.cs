namespace AoC2026.Solutions;

[Solution(1)]
public class Day1 : ISolution
{
  List<int> numbers = new List<int>();
  List<(int,int)> bins = new List<(int,int)>();
  public void Load(string file) {
    numbers = File.ReadAllLines(file).Select(l => int.Parse(l)).ToList();

    bins = numbers.GroupBy(n => n).Select(kv => (kv.Key, kv.Count())).OrderBy(p => p.Item2).ToList();
  }

  public void Part1() {
    var threeLargest = ((IEnumerable<(int,int)>)bins).Reverse().Take(3);

    Console.WriteLine("Three largest;");
    foreach (var num in threeLargest)
      Console.WriteLine(num);

    Console.WriteLine($"Part 1: {threeLargest.Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1)).Item1}");
  }

  public void Part2() {
    var threeSmallest = bins.Take(3);

    Console.WriteLine("Three smallest;");
    foreach (var num in threeSmallest)
      Console.WriteLine(num);

    Console.WriteLine($"Part 1: {threeSmallest.Aggregate((1,1), (a, b) => (a.Item1 * b.Item1, 1)).Item1}");
  }
}
