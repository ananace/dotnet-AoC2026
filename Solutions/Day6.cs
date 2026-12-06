namespace AoC2026.Solutions;

[Solution(6)]
public class Day6 : ISolution
{
  Dictionary<int, HashSet<int>> lights = new Dictionary<int, HashSet<int>>();

  public void Load(string file) {
    lights.Clear();
    foreach (var line in File.ReadAllLines(file))
    {
      var parts = line.Split('-');
      var key = int.Parse(parts.First());

      if (!lights.ContainsKey(key))
        lights.Add(key, new HashSet<int>());
      var set = lights[key];

      foreach (var light in parts.Last().Split(',').Select(v => int.Parse(v)))
      {
        set.Add(light);
        if (!lights.ContainsKey(light))
          lights.Add(light, new HashSet<int>());
        var otherside = lights[light];
        otherside.Add(key);
      }
    }
  }

  public void Part1() {
    var removed = new HashSet<int>();
    var toRemove = new List<int>();
    var remaining = lights.Keys.ToList();
    while (remaining.Count > 1)
    {
      toRemove.Clear();
      foreach (var kv in lights)
      {
        var realCount = kv.Value.Count(k => !removed.Contains(k));
        if (realCount < 3)
          toRemove.Add(kv.Key);
      }

      foreach (var light in toRemove)
      {
        remaining.Remove(light);
        removed.Add(light);
      }
    }
    var lastLight = remaining.First();

    Console.WriteLine($"Part 1: {lastLight}");
  }

  public void Part2() {
    bool sample = !lights.ContainsKey(2026);

    var positions = new Dictionary<int, (int x, int y)>();
    if (sample) {
      positions.Add(1, (11, 20));
      positions.Add(2, (10, 22));
      positions.Add(3, (12, 20));
      positions.Add(7, (-1, -1));
    } else {
      positions.Add(1, (47, 30));
      positions.Add(2, (29, 59));
      positions.Add(3, (56, 35));
      positions.Add(2026, (-1, -1));
    }
    var wanted12 = (
      positions[2].x - positions[1].x,
      positions[2].y - positions[1].y
    );
    var grid = BuildGrid();

    (int x, int y) solutionPos = (-1, -1);
    for (int iter = 0; iter < 8; ++iter)
    {
      var indices = new Dictionary<int, int>();

      for (int y = 0; y < grid.size; ++y)
      {
        for (int x = 0; x < grid.size; ++x)
          if (positions.ContainsKey(grid.vertices[y * grid.size + x]))
          {
            indices.Add(grid.vertices[y * grid.size + x], y * grid.size + x);
            if (indices.Count == positions.Count)
              break;
          }

        if (indices.Count == positions.Count)
          break;
      }
      
      var diff12 = (
        (indices[2] % grid.size) - (indices[1] % grid.size),
        (indices[2] / grid.size) - (indices[1] / grid.size)
      );

      if (diff12 == wanted12)
      {
        var delta = (
          (indices[1] % grid.size) - positions[1].x,
          (indices[1] / grid.size) - positions[1].y
        );
        var solutionInd = indices[positions.Keys.Last()];

        solutionPos = (
          (solutionInd % grid.size) - delta.Item1,
          (solutionInd / grid.size) - delta.Item2
        );

        break;
      }

      if ((iter + 1) % 4 == 0)
      {
        // Console.WriteLine("Flipping grid");
        var flipped = new int[grid.size * grid.size];
        for (int y = 0; y < grid.size; ++y)
          for (int x = 0; x < grid.size; ++x)
            flipped[y * grid.size + x] = grid.vertices[y * grid.size + (grid.size - x - 1)];
        grid.vertices = flipped;
      }
      else
      {
        // Console.WriteLine("Rotating grid");
        var rotated = new int[grid.size * grid.size];
        for (int y = 0; y < grid.size; ++y)
          for (int x = 0; x < grid.size; ++x)
            rotated[y * grid.size + x] = grid.vertices[(grid.size - x - 1) * grid.size + y];
        grid.vertices = rotated;
      }
    }

    if (solutionPos == (-1, -1))
      throw new ApplicationException("Failed to find solution");

    Console.WriteLine($"Part 2: {solutionPos}");
  }

  (int[] vertices, int size) BuildGrid()
  {
    var gridSize = (int)Math.Sqrt(lights.Keys.Count);
    var grid = new int[gridSize * gridSize];

    var corners = lights.Where(f => f.Value.Count == 2);
    var startPoint = corners.First();
    grid[0] = startPoint.Key;
    var topLine = FindCorner(startPoint.Key, startPoint.Value.First(), lights[startPoint.Value.First()], gridSize);

    int i = 1;
    foreach (var node in topLine)
      grid[i++] = node;

    for (int y = 1; y < gridSize; ++y)
      for (int x = 0; x < gridSize; ++x)
      {
        var above = grid[(y - 1) * gridSize + x];
        var candidates = lights[above];
        grid[y * gridSize + x] = candidates.First(c => !grid.Contains(c));
      }

    return (grid, gridSize);
  }

  IEnumerable<int> FindCorner(int from, int at, IEnumerable<int> candidates, int distance)
  {
    if (distance <= 0)
      return new int[0];

    foreach (var candidate in candidates)
    {
      if (candidate == from)
        continue;
      if (lights[candidate].Count == 2)
        return new int[] { at, candidate };
      if (lights[candidate].Count != 3)
        continue;

      var test = FindCorner(at, candidate, lights[candidate], distance - 1);
      if (test.Any())
        return new int[] { at }.Concat(test);
    }

    return new int[0];
  }
}
