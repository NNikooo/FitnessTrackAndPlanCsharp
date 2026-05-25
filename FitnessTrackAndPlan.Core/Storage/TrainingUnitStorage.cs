using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessTrackAndPlan.Core.Models;

namespace FitnessTrackAndPlan.Core.Storage;

public class TrainingUnitStorage
{
    private const string FilePath = "res/trainingUnits.json";

    public List<TrainingUnit> Load()
    {
        if (!File.Exists(FilePath))
        {
            return [];
        }

        string json = File.ReadAllText(FilePath);

        JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());

        List<TrainingUnit>? trainings = JsonSerializer.Deserialize<List<TrainingUnit>>(json, options);

        return trainings ?? [];
    }
    public void Save(List<TrainingUnit> trainingUnits)
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        options.Converters.Add(new JsonStringEnumConverter());

        string json = JsonSerializer.Serialize(trainingUnits, options);

        File.WriteAllText(FilePath, json);
    }

}