namespace FitnessTrackAndPlan.CLI;

public class Program
{
    public static void Main(string[] args)
    {
        var handler = new CommandHandler();
        handler.Handle(args);
    }
}
