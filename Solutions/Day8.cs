namespace AoC2026.Solutions;

[Solution(8)]
public class Day8 : ISolution
{
  string seed = "";
  int start, length;

  public void Load(string file) {
    foreach (var line in File.ReadAllLines(file).Select(l => l.Trim()))
    {
      if (line.StartsWith("Seed"))
        seed = line.Substring(6);
      else if (line.Contains("start"))
        start = int.Parse(line.Split(": ").Last());
      else
        length = int.Parse(line.Split(": ").Last());
    }
  }

  public void Part1() {
    string password = seed;
    int step = 0;
    while (password.Length < start + length)
    {
      ++step;
      password = password + new string(password.Substring(step - 1, step).Reverse().ToArray());
    }

    Console.WriteLine($"Part 1: {password.Substring(start - 1, length)}");
  }

  public void Part2() {
    var realStart = start + 100000000000000;
    Console.WriteLine($"Part 2: {Generate(realStart, length)}");
  }

  long triangular(long n) => n * (n + 1) / 2;
  long inverseTriangular(long n) {
    var start = (long)Math.Sqrt(2 * n);
    while (triangular(start) < n)
      ++start;
    return start;
  }

  Dictionary<long, int> cache = new Dictionary<long, int>();
  int CalcIndex(long index)
  {
    if (index <= seed.Length)
      return (int)(index - 1);
    if (cache.ContainsKey(index))
      return cache[index];

    var it = inverseTriangular(index - seed.Length);
    var tr = triangular(it + 1) + seed.Length;
    var res = CalcIndex(tr - index - 1);
    cache[index] = res;
    return res;
  }
  string Generate(long start, int len)
  {
    var ret = new char[len];
    for (int i = 0; i < len; ++i)
      ret[i] = seed[CalcIndex(start + i)];

    return new string(ret);
  }
}
