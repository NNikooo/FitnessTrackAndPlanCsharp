using System.Globalization;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.CLI.Commands;

public class ShowTrainingUnitsCommand : Command
{
    public override string Name => "show-training-units";

    public override string Desc => "Show all training unit [filtring with parameters]";

    public override string Help =>
        "Usage:\n" +
        "show-training-units\n" +
        "show-training-units --today\n" +
        "show-training-units --yesterday\n" +
        "show-training-units --tomorrow\n" +
        "show-training-units --close\n" +
        "show-training-units --from dd.MM.yyyy\n" +
        "show-training-units --to dd.MM.yyyy\n" +
        "show-training-units --from dd.MM.yyyy --to dd.MM.yyyy";

    public override void Execute(string[] args)
    {
        TrainingUnitService service = new TrainingUnitService();
        List<TrainingUnit> trainings = [];
        if (args.Length == 1)
        {
            trainings = service.GetAllTrainingUnits();
        }
        else if (args.Length == 2)
        {
            if (args[1] == "--today")
            {
                trainings = service.GetAllTodaysTrainings();
            }
            else if (args[1] == "--yesterday")
            {
                trainings = service.GetAllYesterdaysTrainings();
            }
            else if (args[1] == "--tommorow")
            {
                trainings = service.GetAllTommorowsTrainings();
            }
            else if (args[1] == "--close")
            {
                trainings = service.GetAllCloseToTodayTrainings();
            }
            else
            {
                Console.WriteLine("[ERROR] invalid date input");
                ShowHelp();
                return;
            }
        }
        else if (args.Length == 3)
        {
            if (args[1] == "--from")
            {
                // to zoberiem args[3] a checknem zadany datum a potom to hodim do filtra
                if (DateTime.TryParseExact(args[2], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime result))
                {
                    trainings = service.GetAllDateIntervalTrainings(result, null);
                }
                else
                {
                    Console.WriteLine("[ERROR] invalid date input");
                    ShowHelp();
                    return;
                }

            }
            else if (args[1] == "--to")
            {
                // to zoberiem args[3] a checknem zadany datum a potom to hodim do filtra
                if (DateTime.TryParseExact(args[2], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime result))
                {
                    trainings = service.GetAllDateIntervalTrainings(null, result);
                }
                else
                {
                    Console.WriteLine("[ERROR] invalid date input");
                    ShowHelp();
                    return;
                }
            }
            else
            {
                Console.WriteLine("[ERROR] invalid date input");
                ShowHelp();
                return;
            }
        }
        else if (args.Length == 5)
        {
            if (args[1] == "--from" && args[3] == "--to")
            {
                if (
                    DateTime.TryParseExact(args[2], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime resultFrom) &&
                    DateTime.TryParseExact(args[4], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime resultTo))
                {
                    trainings = service.GetAllDateIntervalTrainings(resultFrom, resultTo);
                }
                else
                {
                    Console.WriteLine("[ERROR] invalid date input");
                    ShowHelp();
                    return;
                }
            }
            else if (args[1] == "--to" && args[3] == "--from")
            {
                if (
                    DateTime.TryParseExact(args[2], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime resultTo) &&
                    DateTime.TryParseExact(args[4], "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime resultFrom))
                {
                    trainings = service.GetAllDateIntervalTrainings(resultFrom, resultTo);
                }
                else
                {
                    Console.WriteLine("[ERROR] invalid date input");
                    ShowHelp();
                    return;
                }
            }
            else
            {
                Console.WriteLine("[ERROR] invalid date input");
                ShowHelp();
                return;
            }
        }
        else
        {
            Console.WriteLine("[ERROR] invalid input");
            ShowHelp();
            return;
        }
        if (trainings.Count == 0)
        {
            Console.WriteLine("[INFO] No trainings found");
            return;
        }

        foreach (var unit in trainings)
        {
            Console.WriteLine("====================");
            Console.WriteLine(unit);
        }

    }
}