using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MaksIT.LTO.Backup.UI.ViewModels;
using MaksIT.LTO.Backup.UI.Windows;


namespace MaksIT.LTO.Backup.UI;

public partial class MainWindow : Window {
  public MainWindow() {
    InitializeComponent();
  }

  public MainWindow(MainViewModel viewModel, IDialogService dialogs) : this() {
    dialogs.Owner = this;
    DataContext = viewModel;
    Opened += async (_, _) => await WhatsNewWindow.ShowIfNeededAsync(this, viewModel.ConfigurationFiles);
    Closed += (_, _) => viewModel.Dispose();
    viewModel.PropertyChanged += OnViewModelPropertyChanged;
  }

  private void OnLogsClick(object? sender, RoutedEventArgs e) =>
    _ = LogWindow.ShowAsync(this);

  private void OnAboutClick(object? sender, RoutedEventArgs e) =>
    _ = AboutWindow.ShowAsync(this);

  private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e) {
    if (e.PropertyName != nameof(MainViewModel.LogText))
      return;

    LogTextBox.CaretIndex = LogTextBox.Text?.Length ?? 0;
  }
}
