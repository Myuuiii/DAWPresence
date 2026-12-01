using System.Diagnostics.CodeAnalysis;

namespace DAWPresence.DAWs;

public class Cubase16 : Daw
{
    [SetsRequiredMembers]
    public Cubase16()
    {
        ProcessName = "Cubase 16";
        DisplayName = "Cubase 16";
        ImageKey = "image";
        ApplicationId = "1223993322243362898";
        WindowTrim = "Cubase";
        TitleOffset = 0;
    }

    public override string ParseProjectName(string title)
    {
        const string prefix = "Cubase";
        if (!title.StartsWith(prefix)) return "";
        var rest = title.Substring(prefix.Length);
        var parts = rest.Split(" - ");
        return parts.Length > 1 ? parts[^1] : "";
    }

    public override string GetProjectNameFromProcessWindow()
    {
        var process = GetProcess();
        if (process is null) return "";
        return ParseProjectName(process.MainWindowTitle);
    }
}