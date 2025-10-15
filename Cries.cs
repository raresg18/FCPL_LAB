namespace ConsoleApp1GRares;

public class Cries
{
    public string legacy { get; set; }
    public string latest { get; set; }
    public override string ToString()
    {
        return "\n Legacy: " + legacy + "\n" + " Latest: " + latest;
    }
}