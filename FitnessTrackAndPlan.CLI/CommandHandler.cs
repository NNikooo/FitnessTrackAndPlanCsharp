using FitnessTrackAndPlan.CLI.Commands;

namespace FitnessTrackAndPlan.CLI;

public class CommandHandler
{
    private readonly List<Command> commands = [];
    public CommandHandler()
    {
        commands.Add(new HelpCommand(commands));
        commands.Add(new ShowTrainingUnitsCommand());
        commands.Add(new AddTrainingUnitCommand());
        commands.Add(new UpdateTrainingUnitCommand());
        commands.Add(new DeleteTrainingUnitCommands());
        commands.Add(new AddExerciseCommand());
        commands.Add(new UpdateExerciseCommand());
        commands.Add(new DeleteExerciseCommand());
    }

    public void Handle(string[] args)
    {
        if (args.Length == 0 || args[0] == "--help")
        {
            commands.First(command => command.Name == "--help").Execute(args);
            return;
        }

        Command? selectedCommand = commands
            .FirstOrDefault(command => command.Name == args[0].ToLower());

        if (selectedCommand == null)
        {
            Console.WriteLine($"Unknown command: {args[0]}");
            commands.First(command => command.Name == "--help").Execute(args);
            return;
        }

        selectedCommand.Execute(args);
        return;

    }
}