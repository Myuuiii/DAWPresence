using System.Diagnostics.CodeAnalysis;

namespace DAWPresence.DAWs;

public class LemonStudio : Daw
{
    [SetsRequiredMembers]
    public LemonStudio()
    {
        ProcessName = "LemonStudioNightly";
        DisplayName = "Lemon Studio Nightly";
        ImageKey = "lemonstudio";
        ApplicationId = "1579598617084436644";
        WindowTrim = string.Empty;
        HideDetails = true;
    }

    // The title does not change when a project is opened.
    public override string ParseProjectName(string title) => string.Empty;

    public override string GetProjectNameFromProcessWindow() => string.Empty;
}
