using FitnessTrackAndPlan.CLI.Helpers;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class AddExerciseCommand : Command
{
    public override string Name => "add-exercise";

    public override string Desc => "Add exercise to training unit";

    public override string Help =>
        "Usage:\n" +
        "add-exercise " +
        "<training-id> " +
        "--name <name> " +
        "--sets <sets> " +
        "--reps <reps>";
    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();

        if (args.Length != 8)
        {
            Console.WriteLine("[ERROR] invalid arguments count");
            ShowHelp();
            return;
        }

        string trgIdStr;
        string name;
        string setsStr;
        string repsStr;

        try
        {
            trgIdStr = args[1];
            name = InputHelper.GetArgumentValue(args, "--name");
            setsStr = InputHelper.GetArgumentValue(args, "--sets");
            repsStr = InputHelper.GetArgumentValue(args, "--reps");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
            return;
        }

        int trgId;
        if (!int.TryParse(trgIdStr, out trgId))
        {
            Console.WriteLine("[ERROR] invalid training id format");
            ShowHelp();
            return;
        }


        int sets;
        if (!int.TryParse(setsStr, out sets))
        {
            Console.WriteLine("[ERROR] invalid sets format");
            ShowHelp();
            return;
        }

        int reps;
        if (!int.TryParse(repsStr, out reps))
        {
            Console.WriteLine("[ERROR] invalid reps format");
            ShowHelp();
            return;
        }

        TrainingExercise newExercise = new()
        {
            Name = name,
            Sets = sets,
            Reps = reps
        };

        try
        {
            service.AddExercise(trgId, newExercise);
            Console.WriteLine("[INFO] Exercise added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
            ShowHelp();
        }
    }
}