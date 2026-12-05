using Avalonia.Controls;
using MaksIT.Core.UI.Logs;
using MaksIT.LTO.Backup.Shared;
using CoreLog = MaksIT.Core.UI.Logs.LogWindow;


namespace MaksIT.LTO.Backup.UI.Windows;

public static class LogWindow {
  public static Task ShowAsync(Window owner) =>
    CoreLog.ShowAsync(owner, new DesktopLogOptions {
      Directory = () => UserSettingsPath.LogsDirectory(ConfigurationFileService.ProductFolder)
    });
}
