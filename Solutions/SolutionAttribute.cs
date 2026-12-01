[System.AttributeUsage(System.AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
sealed class SolutionAttribute : System.Attribute
{
  public int Day { get; private set; }

  public SolutionAttribute(int Day)
  {
    this.Day = Day;
  }
  
}
