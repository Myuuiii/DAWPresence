using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace DAWPresence.DAWs;

public class Reaper : Daw
{
    private const string MainWindowClassName = "REAPERwnd";

    private static readonly Regex TitleRegex =
        new(@"^(?<project>.+?)\s+[-\u2013\u2014]\s+REAPER\s+v\d",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    [SetsRequiredMembers]
    public Reaper()
    {
        ProcessName = "reaper";
        DisplayName = "Reaper";
        ImageKey = "reaper";
        ApplicationId = "1082950869856821308";
        WindowTrim = " - REAPER v";
        TitleOffset = 0;
    }

    public override string ParseProjectName(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return "";
        var match = TitleRegex.Match(title);
        return match.Success ? match.Groups["project"].Value.Trim() : "";
    }

    public override string GetProjectNameFromProcessWindow()
    {
        foreach (var process in Process.GetProcessesByName(ProcessName))
        {
            var titles = new[] { NativeWindow.FindWindowTitleByClassName(process.Id, MainWindowClassName) }
                .Concat(NativeWindow.GetWindowTitles(process.Id))
                .Append(process.MainWindowTitle);

            foreach (var title in titles)
            {
                var name = ParseProjectName(title ?? "");
                if (!string.IsNullOrEmpty(name)) return name;
            }
        }

        return "";
    }
}