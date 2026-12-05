using System.Reflection;


namespace MaksIT.LTO.Backup.Shared;

public static class ReleaseNotes {
  public const string ResourceName = "MaksIT.LTO.Backup.Shared.WHATSNEW.md";

  public static string Text() {
    using var stream = typeof(ReleaseNotes).Assembly.GetManifestResourceStream(ResourceName);

    if (stream is null)
      return "";

    using var reader = new StreamReader(stream);

    return reader.ReadToEnd();
  }

  public static string Version() {
    var assembly = Assembly.GetEntryAssembly() ?? typeof(ReleaseNotes).Assembly;
    var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    if (string.IsNullOrWhiteSpace(informational))
      return assembly.GetName().Version?.ToString() ?? "";

    var plus = informational.IndexOf('+', StringComparison.Ordinal);

    return plus > 0 ? informational[..plus] : informational;
  }
}
