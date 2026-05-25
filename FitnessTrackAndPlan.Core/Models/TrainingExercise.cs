namespace FitnessTrackAndPlan.Core.Models;

public class TrainingExercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Sets { get; set; }
    public int Reps { get; set; }

    public override string ToString()
    {
        return
            $"[{Id}] Name: {Name} - {Sets} x {Reps}";
    }
}