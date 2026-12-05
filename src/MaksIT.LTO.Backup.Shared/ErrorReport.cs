using System.Reflection;
using MaksIT.Core.Desktop;


namespace MaksIT.LTO.Backup.Shared;

/// <summary>Formats unhandled exceptions for a copyable dialog and a crash log file.</summary>
public static class ErrorReport {
  public static string Capture(Exception exception) =>
    CrashReport.Capture(
      exception,
      "LTO Backup " + Version(),
      "MaksIT",
      () => UserSettingsPath.LogsDirectory(ConfigurationFileService.ProductFolder));

  public static string Format(Exception exception) =>
    CrashReport.Format(exception, "LTO Backup " + Version(), "MaksIT");

  private static string Version() {
    var version = Assembly.GetEntryAssembly()?.GetName().Version;

    return version is null ? "" : version.ToString();
  }
}
