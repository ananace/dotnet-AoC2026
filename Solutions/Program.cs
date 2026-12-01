var solutions = System.Reflection.Assembly.GetExecutingAssembly().GetTypes()
  .Where(t => t.CustomAttributes.Any(att => att.AttributeType == typeof(SolutionAttribute)));

bool sampleFirst = args.Any(arg => arg == "-s");

// TODO: choose solution day
Console.WriteLine("Running last solution;");

var solution = Activator.CreateInstance(solutions.Last()) as AoC2026.Solutions.ISolution;
if (solution == null)
  throw new ApplicationException("Failed to create solution");
var day = solution.GetType().GetCustomAttributes(false).OfType<SolutionAttribute>().First();

Console.WriteLine($"Attempting solution for day {day.Day}");
var inputs = new[] {
  $"day{day.Day}.solution.txt",
  $"Day{day.Day}.solution.txt",
  $"day{day.Day}.sample.txt",
  $"Day{day.Day}.sample.txt",
};
if (sampleFirst)
  inputs = inputs.Reverse().ToArray();

bool loaded = false;
foreach (var inp in inputs)
  if (File.Exists(inp))
  {
    Console.WriteLine($"Loading data from {inp}");
    solution.Load(inp);
    loaded = true;
    break;
  }

if (!loaded)
  throw new ApplicationException("Failed to find input data");

solution.Part1();
solution.Part2();
