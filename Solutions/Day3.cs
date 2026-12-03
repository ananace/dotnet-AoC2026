namespace AoC2026.Solutions;

[Solution(3)]
public class Day3 : ISolution
{
  string map = "";
  (int w, int h) size = (0, 0);

  public void Load(string file) {
    var data = File.ReadAllText(file).Trim();
    size = (data.IndexOf('\n'), data.Count('\n') + 1);
    map = data.Replace("\n", "");

    Console.WriteLine($"Loaded map {size}");
  }

  public void Part1() {
    int squares = 0;

    int offset = map.IndexOf('#');
    while (offset >= 0)
    {
      var curOffset = offset;
      offset = map.IndexOf('#', offset + 1);

      var x = curOffset % size.w;
      var y = curOffset / size.w;

      if (x >= size.w - 2 || y >= size.h - 2)
        continue;

      var max = Math.Max(size.w - x, size.h - y);
      for (var it = 1; it < max; ++it)
      {
        if (!IsSquare(x, y, it))
          continue;

        squares++;
      }
    }

    Console.WriteLine($"Part 1: {squares}");
  }

  public void Part2() {
    int squares = 0;

    int offset = map.IndexOf('#');
    while (offset >= 0)
    {
      var curOffset = offset;
      offset = map.IndexOf('#', offset + 1);

      var x = curOffset % size.w;
      var y = curOffset / size.w;

      var max = Math.Max(size.w - x, size.h - y);
      for (var it = 1; it < max; ++it)
      {
        for (var skew = 0; skew < it; ++skew)
        {
          if (!IsSquare(x - skew, y, it, skew))
            continue;

          squares++;
        }
      }
    }

    Console.WriteLine($"Part 2: {squares}");
  }

  public bool IsBarred(int x, int y)
    => x >= 0 && y >= 0 && x < size.w && y < size.h && map[y * size.w + x] == '#';
  public bool IsSquare(int x, int y, int size, int skew = 0) 
    => IsBarred(x + size, y + skew) && IsBarred(x + size - skew, y + size) && IsBarred(x, y + size - skew);
}
