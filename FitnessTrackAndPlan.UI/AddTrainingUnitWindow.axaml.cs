using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using FitnessTrackAndPlan.Core.Enums;
using FitnessTrackAndPlan.Core.Models;
using FitnessTrackAndPlan.Core.Storage;

namespace FitnessTrackAndPlan.UI;

public partial class AddTrainingUnitWindow : Window
{
    public AddTrainingUnitWindow()
    {
        InitializeComponent();

        TypeComboBox.ItemsSource = Enum.GetValues<TrainingType>();

        TypeComboBox.SelectedItem = TrainingType.Other;
    }

    private void SaveTrainingUnit(object? sender, RoutedEventArgs e)
    {
        MessageTextBlock.Text = "";
        string name = NameTextBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageTextBlock.Text = "[ERROR] Name is required.";
            return;
        }
        if (DatePicker.SelectedDate == null)
        {
            MessageTextBlock.Text = "[ERROR] Date is required.";
            return;
        }
        if (TimePicker.SelectedTime == null)
        {
            MessageTextBlock.Text = "[ERROR] Time is required.";
            return;
        }
        if (TypeComboBox.SelectedItem is not TrainingType type)
        {
            MessageTextBlock.Text = "[ERROR] Training type is required.";
            return;
        }
        if (DurationInput.Value == null || DurationInput.Value <= 0)
        {
            MessageTextBlock.Text = "[ERROR] Duration must be greater than 0.";
            return;
        }

        DateTime date = DatePicker.SelectedDate.Value.Date;
        TimeSpan time = TimePicker.SelectedTime.Value;
        DateTime datetime = date.Add(time);

        TrainingUnit training = new()
        {
            Name = name,
            Datetime = datetime,
            Type = type,
            Duration = (int)DurationInput.Value.Value,
            Exercises = []
        };

        try
        {
            TrainingUnitService service = new();
            service.AddTrainingUnit(training);
            MessageTextBlock.Text = "[INFO] Training unit saved successfully.";
        }
        catch (Exception ex)
        {
            MessageTextBlock.Text = $"[ERROR] {ex.Message}";
        }
        Close();

    }

    private void ExitWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}