using FitnessTrackAndPlan.Core.Enums;
using FitnessTrackAndPlan.Core.Models;

namespace FitnessTrackAndPlan.Core.Storage;

public class TrainingUnitService
{
    private readonly TrainingUnitStorage storage = new();
    public List<TrainingUnit> GetAllTrainingUnits()
    {
        return storage.Load();
    }
    public List<TrainingUnit> GetAllTodaysTrainings()
    {
        List<TrainingUnit> trainings = storage.Load();
        return trainings
            .Where(training => training.Datetime.Date == DateTime.Today)
            .ToList();
    }
    public List<TrainingUnit> GetAllYesterdaysTrainings()
    {
        List<TrainingUnit> trainings = storage.Load();
        return trainings
            .Where(training => training.Datetime.Date == DateTime.Today.AddDays(-1))
            .ToList();
    }
    public List<TrainingUnit> GetAllTommorowsTrainings()
    {
        List<TrainingUnit> trainings = storage.Load();
        return trainings
            .Where(training => training.Datetime.Date == DateTime.Today.AddDays(1))
            .ToList();
    }
    public List<TrainingUnit> GetAllCloseToTodayTrainings()
    {
        List<TrainingUnit> trainings = storage.Load();
        DateTime from = DateTime.Today.AddDays(-7);
        DateTime to = DateTime.Today.AddDays(7);

        return trainings
            .Where(training =>
            training.Datetime.Date >= from &&
            training.Datetime.Date <= to)
            .ToList();
    }
    public List<TrainingUnit> GetAllDateIntervalTrainings(DateTime? from, DateTime? to)
    {
        List<TrainingUnit> trainings = storage.Load();
        if (from == null && to == null)
        {
            return GetAllTrainingUnits();
        }
        if (from == null)
        {
            return trainings
            .Where(training =>
            training.Datetime.Date <= to)
            .ToList();
        }
        if (to == null)
        {
            return trainings
            .Where(training =>
            training.Datetime.Date >= from)
            .ToList();
        }

        return trainings
            .Where(training =>
            training.Datetime.Date >= from &&
            training.Datetime.Date <= to)
            .ToList();
    }

    public void AddTrainingUnit(TrainingUnit unit)
    {
        List<TrainingUnit> trainings = storage.Load();

        int newId = trainings.Count == 0
            ? 1
            : trainings.Max(unit => unit.Id) + 1;

        unit.Id = newId;

        if (unit.Duration < 0)
        {
            throw new ArgumentException("duration must be bigger or equal to 0");
        }

        trainings.Add(unit);

        storage.Save(trainings);
    }

    public void UpdateTrainingUnit(
        int id,
        string? name,
        int? duration,
        DateTime? datetime,
        TrainingType? trainingType
        )
    {
        List<TrainingUnit> trainings = storage.Load();

        TrainingUnit? existingTraining = trainings.FirstOrDefault(training => training.Id == id);

        if (existingTraining == null)
        {
            throw new Exception("Training unit not found.");
        }

        if (duration < 0)
        {
            throw new ArgumentException("Duration must be bigger or equal to 0");
        }

        if (name != null)
        {
            existingTraining.Name = name;
        }

        if (duration != null)
        {
            existingTraining.Duration = duration.Value;
        }

        if (datetime != null)
        {
            existingTraining.Datetime = datetime.Value;
        }

        if (trainingType != null)
        {
            existingTraining.Type = trainingType.Value;
        }

        storage.Save(trainings);
    }

    public void DeleteTrainingUnit(int id)
    {
        List<TrainingUnit> trainings = storage.Load();
        TrainingUnit? existingTraining = trainings.FirstOrDefault(training => training.Id == id);

        if (existingTraining == null)
        {
            throw new Exception("Training unit not found.");
        }

        trainings.Remove(existingTraining);

        storage.Save(trainings);

    }

    public void AddExercise(int trgId, TrainingExercise newExercise)
    {
        List<TrainingUnit> trainings = storage.Load();
        TrainingUnit? existingTraining = trainings.FirstOrDefault(training => training.Id == trgId);


        if (existingTraining == null)
        {
            throw new Exception("Training unit not found.");
        }

        List<TrainingExercise> exercises = existingTraining.Exercises;

        int newExId = exercises.Count == 0
            ? 1
            : exercises.Max(exercise => exercise.Id) + 1;

        newExercise.Id = newExId;

        if (newExercise.Sets < 0)
        {
            throw new ArgumentException("sets must be bigger or equal to 0");
        }
        if (newExercise.Reps < 0)
        {
            throw new ArgumentException("reps must be bigger or equal to 0");
        }

        exercises.Add(newExercise);

        storage.Save(trainings);

    }

    public void UpdateExercise(
        int trainingId,
        int exerciseId,
        string? name,
        int? sets,
        int? reps
    )
    {
        List<TrainingUnit> trainings = storage.Load();
        TrainingUnit? existingTraining = trainings.FirstOrDefault(training => training.Id == trainingId);

        if (existingTraining == null)
        {
            throw new Exception("Training unit not found.");
        }

        List<TrainingExercise> exercises = existingTraining.Exercises;

        TrainingExercise? existingExercise = exercises.FirstOrDefault(exercise => exercise.Id == exerciseId);

        if (existingExercise == null)
        {
            throw new Exception("Exercise not found.");
        }

        if (sets < 0)
        {
            throw new ArgumentException("sets must be bigger or equal than 0");
        }

        if (reps < 0)
        {
            throw new ArgumentException("reps must be bigger or equal than 0");

        }

        if (name != null)
        {
            existingExercise.Name = name;
        }
        if (sets != null)
        {
            existingExercise.Sets = sets.Value;
        }
        if (reps != null)
        {
            existingExercise.Reps = reps.Value;
        }

        storage.Save(trainings);
    }

    public void DeleteExercise(int trainingId, int exerciseId)
    {
        List<TrainingUnit> trainings = storage.Load();
        TrainingUnit? existingTraining = trainings.FirstOrDefault(training => training.Id == trainingId);

        if (existingTraining == null)
        {
            throw new Exception("Training unit not found.");
        }

        List<TrainingExercise> exercises = existingTraining.Exercises;

        TrainingExercise? existingExercise = exercises.FirstOrDefault(exercise => exercise.Id == exerciseId);

        if (existingExercise == null)
        {
            throw new Exception("Exercise not found.");
        }

        exercises.Remove(existingExercise);

        storage.Save(trainings);
    }
}