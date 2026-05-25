using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class DeleteExerciseCommand : Command
{
    public override string Name => "delete-exercise";

    public override string Desc => "Delete exercise";

    public override string Help =>
        "Usage:\n" +
        "delete-exercise " +
        "<training-id> " +
        "<exercise-id>";

    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();

        if (args.Length != 3)
        {
            Console.WriteLine("[ERROR] invalid number of arguments");
            ShowHelp();
            return;
        }

        string trainingIdStr = args[1];
        string exerciseIdStr = args[2];

        int trainingId;
        if (!int.TryParse(trainingIdStr, out trainingId))
        {
            Console.WriteLine("[ERROR] Invalid training id format");
            ShowHelp();
            return;
        }

        int exerciseId;
        if (!int.TryParse(exerciseIdStr, out exerciseId))
        {
            Console.WriteLine("[ERROR] Invalid exercise id format");
            ShowHelp();
            return;
        }

        try
        {
            service.DeleteExercise(trainingId, exerciseId);
            Console.WriteLine("[INFO] exercise deleted succesfully");
        }
        catch (Exception e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
        }
    }
}