using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class DeleteTrainingUnitCommands : Command
{
    public override string Name => "delete-training-unit";

    public override string Desc => "Delete trianing unit";

    public override string Help =>
        "Usage:\n" +
        "delete-training-unit <training-id>";

    public override void Execute(string[] args)
    {

        TrainingUnitService service = new TrainingUnitService();

        if (args.Length != 2)
        {
            Console.WriteLine("[ERROR] invalid number of arguments");
            ShowHelp();
            return;
        }

        string idStr = args[1];
        int id;
        if (!int.TryParse(idStr, out id))
        {
            Console.WriteLine("[ERROR] invalid id type");
            ShowHelp();
            return;
        }

        try
        {
            service.DeleteTrainingUnit(id);
            Console.WriteLine("[INFO] traning unit deleted succesfully");
        }
        catch (Exception e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
        }
    }
}