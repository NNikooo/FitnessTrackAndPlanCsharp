namespace FitnessTrackAndPlan.CLI.Commands;

public abstract class Command
{
    public abstract string Name { get; }
    public abstract string Desc { get; }
    public abstract string Help { get; }
    public abstract void Execute(string[] args);
    public void Print()
    {
        Console.WriteLine($"{Name}    {Desc}");
    }

    public void ShowHelp()
    {
        Console.WriteLine("***************************************************************************");
        Console.WriteLine(Help);
        Console.WriteLine("***************************************************************************");
    }
}