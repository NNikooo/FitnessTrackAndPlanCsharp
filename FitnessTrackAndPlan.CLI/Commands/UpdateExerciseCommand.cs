using FitnessTrackAndPlan.CLI.Helpers;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class UpdateExerciseCommand : Command
{
    public override string Name => "update-exercise";

    public override string Desc => "Update exercise";

    public override string Help =>
        "Usage:\n" +
        "update-exercise " +
        "<training-id> " +
        "<exercise-id> " +
        "[--name <name>] " +
        "[--sets <sets>] " +
        "[--reps <reps>]";

    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();

        if (args.Length < 5)
        {
            Console.WriteLine("[ERROR] too less arguments");
            ShowHelp();
            return;
        }

        if (args.Length % 2 == 0)
        {
            Console.WriteLine("[ERROR] arguments doesnt have pairs");
            ShowHelp();
            return;
        }

        string trainingIdStr = args[1];
        string exerciseIdStr = args[2];
        string? name = null;
        string? setsStr = null;
        string? repsStr = null;

        int trainingId;
        if (!int.TryParse(trainingIdStr, out trainingId))
        {
            Console.WriteLine("[ERROR] wrong training id format");
            ShowHelp();
            return;
        }

        int exerciseId;
        if (!int.TryParse(exerciseIdStr, out exerciseId))
        {
            Console.WriteLine("[ERROR] wrong exercise id format");
            ShowHelp();
            return;
        }

        if (args.Contains("--name"))
        {
            name = InputHelper.GetArgumentValue(args, "--name");
        }

        int? sets = null;
        if (args.Contains("--sets"))
        {
            setsStr = InputHelper.GetArgumentValue(args, "--sets");
            if (!int.TryParse(setsStr, out int parsedSets))
            {
                Console.WriteLine("[ERROR] wrong sets format");
                ShowHelp();
                return;
            }

            sets = parsedSets;
        }

        int? reps = null;
        if (args.Contains("--reps"))
        {
            repsStr = InputHelper.GetArgumentValue(args, "--reps");
            if (!int.TryParse(repsStr, out int parsedReps))
            {
                Console.WriteLine("[ERROR] wrong reps format");
                ShowHelp();
                return;
            }

            reps = parsedReps;
        }

        try
        {
            service.UpdateExercise(trainingId, exerciseId, name, sets, reps);
            Console.WriteLine("[INFO] Exercise updated successfully.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
        }

    }
}