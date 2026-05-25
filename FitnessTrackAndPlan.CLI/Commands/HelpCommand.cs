namespace FitnessTrackAndPlan.CLI.Commands;

public class HelpCommand : Command
{
    public override string Name => "--help";
    public override string Desc => "Help command";

    public override string Help =>
        "Usage:\n" +
        "--help\n" +
        "--help <command-name>";

    private List<Command> Commands;

    public HelpCommand(List<Command> commands)
    {
        Commands = commands;
    }

    public override void Execute(string[] args)
    {
        if (args.Length == 1)
        {
            Console.WriteLine("Fitness Track And Plan CLI");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  dotnet run --project FitnessTrackAndPlan.CLI -- <command>");
            Console.WriteLine();
            Console.WriteLine("Commands:");
            foreach (var command in Commands)
            {
                Console.Write("  ");
                command.Print();
            }
            return;
        }
        if (args.Length == 2)
        {
            Command? foundCommand =
                Commands.FirstOrDefault(command =>
                    command.Name == args[1]);
            if (foundCommand == null)
            {
                Console.WriteLine("[ERROR] Command not found.");
                ShowHelp();
                return;
            }
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(foundCommand.Name);
            Console.WriteLine(foundCommand.Desc);
            Console.WriteLine(foundCommand.Help);
            Console.WriteLine("***************************************************************************");

            return;
        }

        Console.WriteLine("[ERROR] Invalid help command usage.");
        ShowHelp();

    }
}