using System.Globalization;
using FitnessTrackAndPlan.CLI.Helpers;
using FitnessTrackAndPlan.Core.Enums;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

class UpdateTrainingUnitCommand : Command
{
    public override string Name => "update-training-unit";

    public override string Desc => "Update training unit";

    public override string Help =>
        "Usage:\n" +
        "update-training-unit " +
        "<training-id> " +
        "[--name <name>] " +
        "[--date dd.MM.yyyy] " +
        "[--time HH:mm] " +
        "[--type <type>] " +
        "[--duration <minutes>]";

    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();

        if (args.Length < 4)
        {
            Console.WriteLine("[ERROR] not enough argumetns");
            ShowHelp();
            return;
        }

        if (args.Length % 2 == 1)
        {
            Console.WriteLine("[ERROR] arguments doesnt have pairs");
            ShowHelp();
            return;
        }

        string idStr = args[1];
        string? name = null;
        int? duration = null;
        TrainingType? trainingType = null;
        DateTime? datetime = null;

        int id;
        if (!int.TryParse(idStr, out id))
        {
            Console.WriteLine("[ERROR] Invalid id format");
            ShowHelp();
            return;
        }

        if (args.Contains("--name"))
        {
            name = InputHelper.GetArgumentValue(args, "--name");
        }

        if (args.Contains("--duration"))
        {
            string durationStr = InputHelper.GetArgumentValue(args, "--duration");
            if (!int.TryParse(durationStr, out int parsedDuration))
            {
                Console.WriteLine("[ERROR] Invalid duration format");
                ShowHelp();
                return;
            }
            duration = parsedDuration;
        }

        if (args.Contains("--type"))
        {
            string typeStr = InputHelper.GetArgumentValue(args, "--type");
            if (!Enum.TryParse(typeStr, true, out TrainingType parsedTrainingType))
            {
                Console.WriteLine("[ERROR] Invalid type format");
                ShowHelp();
                return;
            }

            trainingType = parsedTrainingType;

        }

        if (args.Contains("--date") && args.Contains("--time"))
        {
            string dateStr = InputHelper.GetArgumentValue(args, "--date");
            string timeStr = InputHelper.GetArgumentValue(args, "--time");
            string datetimeStr = $"{dateStr} {timeStr}";

            if (!DateTime.TryParseExact(datetimeStr, "dd.MM.yyyy HH:mm", null, DateTimeStyles.None, out DateTime parsedDatetime))
            {
                Console.WriteLine("[ERROR] Invalid date or time format");
                ShowHelp();
                return;
            }

            datetime = parsedDatetime;

        }

        try
        {
            service.UpdateTrainingUnit(id, name, duration, datetime, trainingType);
            Console.WriteLine("[INFO] Training unit updated successfully.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
        }
    }
}