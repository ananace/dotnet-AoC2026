namespace AoC2026.Solutions;

[Solution(5)]
public class Day5 : ISolution
{
  abstract class Button {
    public abstract long Apply(long Number); 
  }
  abstract class UnaryButton : Button {
    public long Number { get; private set; }

    public UnaryButton(long Number) {
      this.Number = Number;
    }
  }
  abstract class BinaryButton : Button {
    public long NumberA { get; private set; }
    public long NumberB { get; private set; }

    public BinaryButton(long NumberA, long NumberB) {
      this.NumberA = NumberA;
      this.NumberB = NumberB;
    }
  }
  class ButtonAppend : UnaryButton {
    public ButtonAppend(long Number) : base(Number) {}

    public override long Apply(long Number) 
      => long.Parse($"{Number}{this.Number}");
  }
  class ButtonMultiply : UnaryButton {
    public ButtonMultiply(long Number) : base(Number) {}

    public override long Apply(long Number) 
      => Number * this.Number;
  }
  class ButtonDivide : UnaryButton {
    public ButtonDivide(long Number) : base(Number) {}

    public override long Apply(long Number) 
      => Number / this.Number;
  }
  class ButtonTranspose : BinaryButton {
    public ButtonTranspose(long NumberA, long NumberB) : base(NumberA, NumberB) {}

    public override long Apply(long Number)
      => long.Parse(Number.ToString().Replace(NumberA.ToString(), NumberB.ToString()));
  }
  class ButtonOctal : Button {
    public override long Apply(long Number) 
      => long.Parse(Convert.ToString(Number, 8));
  }
  class ButtonRemove : Button {
    public override long Apply(long Number) {
      var str = Number.ToString();
      if (str.Length <= 1)
        return 0;

      return long.Parse(str.Substring(0, str.Length - 1));
    }
  }

  List<Button> buttons = new List<Button>();

  public void Load(string file) {
    buttons = string
      .Join(" ", File.ReadAllLines(file))
      .Split()
      .Select<string, Button>(v => {
        if (v[1] == 'o')
          return new ButtonOctal();
        if (v[1] == 'b')
          return new ButtonRemove();
        if (v.Contains("->"))
        {
          var numbers = v.Replace("[","").Replace("]", "").Split("->").Select(v => long.Parse(v));
          return new ButtonTranspose(numbers.First(), numbers.Last());
        }
        var offset = 1;
        if (!char.IsAsciiDigit(v[offset]))
          offset = 2;

        var number = long.Parse(v.Substring(offset, v.IndexOf(']', offset) - offset));
        switch (v[1]) {
        case '*':
          return new ButtonMultiply(number);
        case '/':
          return new ButtonDivide(number);
        default:
          return new ButtonAppend(number);
        }
      })
    .ToList();
  }

  public void Part1() {
    var results = new HashSet<long>();
    PushButtons(results, buttons, 0, 3);

    Console.WriteLine($"Part 1: {results.Sum()}");
  }

  public void Part2() {
    var results = new HashSet<long>();
    results.Add(0);
    while (true)
    {
      bool modified = false;
      var last = results.ToList();
      foreach (var num in last)
        foreach (var button in buttons)
        {
          var newNum = button.Apply(num);
          if (newNum <= 9999)
            if (results.Add(newNum))
              modified = true;
        }

      if (!modified)
        break;
    }

    Console.WriteLine($"Part 2: {results.Sum()}");
  }

  void PushButtons(HashSet<long> results, IEnumerable<Button> buttons, long number, int remaining)
  {
    results.Add(number);
    if (remaining > 0)
      foreach (var button in buttons)
        PushButtons(results, buttons, button.Apply(number), remaining - 1);
  }
}
