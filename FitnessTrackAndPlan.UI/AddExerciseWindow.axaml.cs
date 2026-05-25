using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.UI;

public partial class AddExerciseWindow : Window
{
    private readonly int trainingId;

    public AddExerciseWindow()
    {
        InitializeComponent();
    }

    public AddExerciseWindow(int trainingId)
    {
        InitializeComponent();
        this.trainingId = trainingId;
    }

    private void SaveExercise(object? sender, RoutedEventArgs e)
    {
        string name = NameTextBox.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageTextBlock.Text = "[ERROR] Name is required.";
            return;
        }
        if (SetsInput.Value == null || SetsInput.Value <= 0)
        {
            MessageTextBlock.Text = "[ERROR] Sets must be greater than 0.";
            return;
        }
        if (RepsInput.Value == null || RepsInput.Value <= 0)
        {
            MessageTextBlock.Text = "[ERROR] Reps must be greater than 0.";
            return;
        }
        TrainingExercise exercise = new()
        {
            Name = name,
            Sets = (int)SetsInput.Value.Value,
            Reps = (int)RepsInput.Value.Value
        };

        try
        {
            TrainingUnitService service = new();
            service.AddExercise(trainingId, exercise);
            Close();
        }
        catch (Exception ex)
        {
            MessageTextBlock.Text = $"[ERROR] {ex.Message}";
        }
    }

    private void ExitWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}