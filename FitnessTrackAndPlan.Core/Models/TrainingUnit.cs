using FitnessTrackAndPlan.Core.Enums;
namespace FitnessTrackAndPlan.Core.Models;

public class TrainingUnit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Datetime { get; set; } = DateTime.Today;

    public TrainingType Type { get; set; } = TrainingType.Other;
    public int Duration { get; set; }
    public List<TrainingExercise> Exercises { get; set; } = [];

    public override string ToString()
    {
        string exercisesText = string.Empty;
        foreach (var ex in Exercises)
        {
            exercisesText += "  " + ex.ToString() + "\n";
        }
        return
            $"Training ID: {Id}\n" +
            $"Name: {Name}\n" +
            $"Date: {Datetime:dd.MM.yyyy}\n" +
            $"Time: {Datetime:HH.mm}\n" +
            $"Type: {Type}\n" +
            $"Duration: {Duration} minutes\n" +
            $"Exercises:\n" +
            $"{exercisesText}";
    }



}