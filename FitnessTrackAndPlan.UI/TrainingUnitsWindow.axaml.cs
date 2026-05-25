using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.UI;

public partial class TrainingUnitsWindow : Window
{
    public TrainingUnitsWindow()
    {
        InitializeComponent();
        TrainingUnitService service = new();
        TrainingUnitsListBox.ItemsSource = service.GetAllTrainingUnits();
        RefreshTrainingUnits();
    }

    private void DeleteSelectedTraining(object? sender, RoutedEventArgs e)
    {
        if (TrainingUnitsListBox.SelectedItem is not TrainingUnit selectedTraining)
        {
            return;
        }

        try
        {
            TrainingUnitService service = new();
            service.DeleteTrainingUnit(selectedTraining.Id);
            TrainingUnitsListBox.ItemsSource = service.GetAllTrainingUnits();
        }
        catch (Exception ex)
        {
            MessageTextBlock.Text = $"[ERROR] {ex.Message}";

        }
    }

    private void OpenAddExerciseWindow(object? sender, RoutedEventArgs e)
    {
        if (TrainingUnitsListBox.SelectedItem is not TrainingUnit selectedTraining)
        {
            MessageTextBlock.Text = "[ERROR] Select training first.";
            return;
        }

        AddExerciseWindow window = new(selectedTraining.Id);
        window.Closed += (_, _) => RefreshTrainingUnits();
        window.Show();
    }

    private void RefreshTrainingUnits()
    {
        TrainingUnitService service = new();
        TrainingUnitsListBox.ItemsSource = service.GetAllTrainingUnits();
    }

    private void ExitWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}