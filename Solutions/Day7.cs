namespace AoC2026.Solutions;

[Solution(7)]
public class Day7 : ISolution
{
  interface ILocation {
    public (int x, int y) GetPosition(IDictionary<string, (int x, int y)> points);
    public bool IsSimpleSolve(IDictionary<string, (int x, int y)> points);
  }
  class OffsetLocation : ILocation {
    public string Location { get; set; } = "";
    public (int x, int y) Offset { get; set; } = (0, 0);

    public (int x, int y) GetPosition(IDictionary<string, (int x, int y)> points)
    {
      var point = points[Location];

      return (
        point.x + Offset.x,
        point.y + Offset.y
      );
    }
    public bool IsSimpleSolve(IDictionary<string, (int x, int y)> points)
      => points.ContainsKey(Location);
  }
  class MidpointLocation : ILocation {
    public string LocationA { get; set; } = "";
    public string LocationB { get; set; } = "";

    public (int x, int y) GetPosition(IDictionary<string, (int x, int y)> points)
    {
      var pointA = points[LocationA];
      var pointB = points[LocationB];
      return (
        (pointA.x + pointB.x) / 2,
        (pointA.y + pointB.y) / 2
      );
    }
    public bool IsSimpleSolve(IDictionary<string, (int x, int y)> points)
      => points.ContainsKey(LocationA) && points.ContainsKey(LocationB);
  }

  Dictionary<string, List<ILocation>> clues = new Dictionary<string, List<ILocation>>();
  Dictionary<string, (int x, int y)> locations = new Dictionary<string, (int x, int y)>();
  public void Load(string file) {
    foreach (var line in File.ReadAllLines(file))
    {
      var key = line.Substring(0, line.IndexOf(' '));
      if (locations.ContainsKey(key))
        continue;

      var point = line.Substring(line.IndexOf("is") + 3);
      switch (point[0])
      {
      case 'a': {
        var points = point.Substring(3).Split(',');
        locations[key] = (int.Parse(points[0]), int.Parse(points[1]));
      }; break;
      case 'b': {
          var parts = point.Substring(8).Split(" and ");
          if (!clues.ContainsKey(key))
            clues[key] = new List<ILocation>();
          clues[key].Add(new MidpointLocation() {
              LocationA = parts[0],
              LocationB = parts[1]
            }
          );
        }; break;
      default: {
          var parts = point.Split(" from ");
          var offset = parts[0].Split(',');
          if (!clues.ContainsKey(key))
            clues[key] = new List<ILocation>();
          clues[key].Add(new OffsetLocation() {
              Offset = (int.Parse(offset[0]), int.Parse(offset[1])),
              Location = parts[1]
            }
          );
        }; break;
      }
    }

    bool solved = false;
    do
    {
      solved = false;
      foreach (var clue in clues)
      {
        if (locations.ContainsKey(clue.Key))
          continue;

        foreach (var test in clue.Value)
          if (test.IsSimpleSolve(locations)) {
            locations[clue.Key] = test.GetPosition(locations);
            solved = true;
            break;
          }
      }
    } while (solved);
  }

  public void Part1() {
    var shovel = locations["SHOVEL"];
    Console.WriteLine($"Part 1: {shovel.x},{shovel.y}");
  }

  public void Part2() {
    if (locations.ContainsKey("X"))
    {
      var spot = locations["X"];
      Console.WriteLine($"Part 2: {spot.x},{spot.y}");
    }

    // TODO: reverse solver
  }
}
