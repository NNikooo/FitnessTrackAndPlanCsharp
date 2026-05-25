using System.Globalization;
using FitnessTrackAndPlan.CLI.Helpers;
using FitnessTrackAndPlan.Core.Enums;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class AddTrainingUnitCommand : Command
{
    public override string Name => "add-training-unit";

    public override string Desc => "Add training unit";

    public override string Help =>
        "Usage:\n" +
        "add-training-unit " +
        "--name <name> " +
        "--date dd.MM.yyyy " +
        "--time HH:mm " +
        "--type <type> " +
        "--duration <minutes>";

    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();

        if (args.Length != 11)
        {
            Console.WriteLine("[ERROR] invalid arguments count");
            ShowHelp();
            return;
        }

        string name;
        string dateStr;
        string timeStr;
        string typeStr;
        string durationStr;

        try
        {
            name = InputHelper.GetArgumentValue(args, "--name");
            dateStr = InputHelper.GetArgumentValue(args, "--date");
            timeStr = InputHelper.GetArgumentValue(args, "--time");
            typeStr = InputHelper.GetArgumentValue(args, "--type");
            durationStr = InputHelper.GetArgumentValue(args, "--duration");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"[ERROR] {e.Message}");
            ShowHelp();
            return;
        }

        int duration;
        if (!int.TryParse(durationStr, out duration))
        {
            Console.WriteLine("[ERROR] Duration must be a number.");
            ShowHelp();
            return;
        }

        TrainingType type;
        if (!Enum.TryParse<TrainingType>(typeStr, true, out type))
        {
            Console.WriteLine("[ERROR] Invalid training type.");
            ShowHelp();
            return;
        }

        string datetimeStr = $"{dateStr} {timeStr}";
        DateTime datetime;
        if (!DateTime.TryParseExact(datetimeStr, "dd.MM.yyyy HH:mm", null, DateTimeStyles.None, out datetime))
        {
            Console.WriteLine("[ERROR] Invalid date or time format.");
            ShowHelp();
            return;
        }

        TrainingUnit unit = new()
        {
            Name = name,
            Datetime = datetime,
            Type = type,
            Duration = duration
        };

        try
        {
            service.AddTrainingUnit(unit);
            Console.WriteLine("[INFO] Training added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
            ShowHelp();
        }
    }
}