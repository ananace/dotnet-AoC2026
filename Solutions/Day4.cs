namespace AoC2026.Solutions;

[Solution(4)]
public class Day4 : ISolution
{
  List<string> barcodes = new List<string>();
  public void Load(string file) {
    barcodes = File.ReadAllLines(file).Select(l => l.Trim()).ToList();
  }

  public void Part1() {
    int sum = barcodes.Select(bc => HandleBarcode(bc.AsSpan())).Sum();

    Console.WriteLine($"Part 1: {sum}");
  }

  public void Part2() {
    string barcode = string.Join("", barcodes);
    int sum = HandleBarcode(barcode.AsSpan());

    Console.WriteLine($"Part 2: {sum}");
  }

  int HandleBarcode(ReadOnlySpan<char> barcode)
  {
    for (int len = 1; len <= barcode.Length; ++len)
      if (TestString(barcode.Slice(0, len), barcode))
        return len;
    throw new ApplicationException($"Failed to solve barcode {barcode}");
  }

  bool TestString(ReadOnlySpan<char> slice, ReadOnlySpan<char> line)
  {
    var pattern = slice.ToArray();

    for (int i = 0; i < line.Length; ++i)
    {
      int ppos = i % pattern.Length;
      if (pattern[ppos] == line[i])
        continue;

      if (pattern[ppos] == '?')
      {
        pattern[ppos] = line[i];
        continue;
      }

      if (line[i] == '?')
        continue;

      return false;
    }

    return true;
  }
}
