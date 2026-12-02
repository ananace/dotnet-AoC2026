namespace AoC2026.Solutions;

[Solution(2)]
public class Day2 : ISolution
{
  readonly string colorline = "roygbvroygbv";
  string program = "";

  public void Load(string file) {
    program = File.ReadAllText(file).Trim();
  }

  public void Part1() {
    ulong pos = 0;

    foreach (var c in program)
    {
      int offset = (int)(pos % (ulong)(colorline.Length / 2) + 1);
      var index = colorline.Substring(offset).IndexOf(c);
      pos += (ulong)index + 1;
    }

    Console.WriteLine($"Part 1: {pos}");
  }

  public void Part2() {
    int removed = 5;
    foreach (var c in "vbgyo")
    {
      if (program.Contains(c))
        break;
      removed--;
    }

    Console.WriteLine($"Part 2: {program.Length * 6 - removed}");
  }
}
