using System.Collections.Concurrent;
using System.IO;

namespace MsTeamsLocal;

public static class IconRenderer
{
    private static readonly ConcurrentDictionary<string, string> Images = new();

    public static string Render(ActionDescriptor d, TeamsSnapshot s, string? audioIconType = null)
    {
        string state = d.Kind switch
        {
            ActionKind.ToggleMute when s.Muted => "alternate",
            ActionKind.ToggleCamera when s.CameraOff => "alternate",
            ActionKind.RaiseHand when s.HandRaised => "alternate",
            ActionKind.ShareScreen when s.Sharing => "alternate",
            ActionKind.AudioDevice when audioIconType is "speaker" or "headset" => audioIconType,
            _ => "key",
        };
        if (!ActionCatalog.IsActionable(d, s))
            state = state == "key" ? "disabled" : state + "-disabled";

        var path = Path.Combine(AppContext.BaseDirectory, "imgs", "actions", d.Id, state + "@2x.png");
        return Images.GetOrAdd(path, static file =>
            "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(file)));
    }
}
