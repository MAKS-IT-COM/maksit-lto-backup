using System.Reflection;
using Avalonia.Controls;
using CoreAbout = MaksIT.Core.UI.About.AboutWindow;
using CoreContact = MaksIT.Core.UI.About.AppContact;
using CoreInfo = MaksIT.Core.UI.About.DesktopAppInfo;


namespace MaksIT.LTO.Backup.UI.Windows;

public static class AboutWindow {
  public static Task ShowAsync(Window owner) =>
    CoreAbout.ShowAsync(owner, new CoreInfo {
      Brand = "MaksIT",
      ProductName = "LTO Backup",
      Summary = "Operations console",
      Version = Version(),
      Credits = "Maksym Sadovnychyy",
      Contributors = ["Rafael Thomazi Bratti"],
      License = "GNU General Public License v2",
      Copyright = $"Copyright {DateTime.UtcNow.Year} Maksym Sadovnychyy (MAKS-IT)",
      Site = "maks-it.com",
      SiteUri = "https://maks-it.com",
      Title = "About LTO Backup",
      Contacts = [
        new CoreContact("Security", "security@maks-it.com"),
        new CoreContact("Support", "support@maks-it.com")
      ]
    });

  private static string Version() {
    var version = Assembly.GetEntryAssembly()?.GetName().Version;

    return version is null ? "" : version.ToString();
  }
}
