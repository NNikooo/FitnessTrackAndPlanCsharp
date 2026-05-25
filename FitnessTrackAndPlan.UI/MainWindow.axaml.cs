using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FitnessTrackAndPlan.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenTrainingUnitsWindow(object? sender, RoutedEventArgs e)
    {
        TrainingUnitsWindow window = new();
        window.Show();
    }
    private void OpenAddTrainingUnitWindow(object? sender, RoutedEventArgs e)
    {
        AddTrainingUnitWindow window = new();
        window.Show();
    }

    private void ExitApplication(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}