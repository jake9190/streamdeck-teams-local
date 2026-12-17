using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MsTeamsLocal;

/// <summary>
/// Generates the custom Audio Device and category PNGs, preserving imported button artwork.
/// </summary>
public static class IconEmitter
{
    private const string CategoryBg = "#4B53BC";
    private const string CategoryFg = "#FFFFFF";

    public static void EmitAll(string pluginRoot)
    {
        // RenderTargetBitmap / DrawingVisual require an STA thread.
        var thread = new Thread(() =>
        {
            try { RenderAll(pluginRoot); }
            catch (Exception ex) { Log.Error("icon emit failed", ex); throw; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join();
    }

    private static void RenderAll(string pluginRoot)
    {
        var imgs = Path.Combine(pluginRoot, "imgs");
        var dir = Path.Combine(imgs, "actions", "audio-device");
        RenderPng("icon", 20, Path.Combine(dir, "icon.png"));
        RenderPng("icon", 40, Path.Combine(dir, "icon@2x.png"));
        foreach (var name in new[] { "key", "speaker", "headset" })
        {
            var disabled = name == "key" ? "disabled" : name + "-disabled";
            foreach (var (size, suffix) in new[] { (72, ".png"), (144, "@2x.png") })
            {
                RenderPng(name, size, Path.Combine(dir, name + suffix));
                RenderPng(name, size, Path.Combine(dir, disabled + suffix), disabled: true);
            }
        }

        // Category / plugin icon: Teams-purple tile with the white mic glyph.
        var pluginDir = Path.Combine(imgs, "plugin");
        RenderPng("category", 28, Path.Combine(pluginDir, "category-icon.png"));
        RenderPng("category", 56, Path.Combine(pluginDir, "category-icon@2x.png"));
    }

    private static void RenderPng(string name, int size, string path, bool disabled = false)
    {
        double s = size / 144.0; // icons are designed in a 144×144 space
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.PushTransform(new ScaleTransform(s, s));
            if (name == "category")
            {
                dc.DrawRoundedRectangle(new SolidColorBrush(ParseColor(CategoryBg)), null,
                    new Rect(6, 6, 132, 132), 28, 28);
                dc.PushTransform(new MatrixTransform(0.32, 0, 0, 0.32, 31, 31));
                dc.DrawGeometry(new SolidColorBrush(ParseColor(CategoryFg)), null, Geometry.Parse("F1 " + MicrophoneFill));
                dc.Pop();
            }
            else
            {
                DrawAudio(dc, name, disabled);
            }
            dc.Pop();
        }

        var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var stream = File.Create(path);
        encoder.Save(stream);
    }

    private static Color ParseColor(string hex) => (Color)ColorConverter.ConvertFromString(hex)!;

    // Phosphor Icons (MIT), 256x256 viewBox.
    private const string MicrophoneFill = "M80,128V64a48,48,0,0,1,96,0v64a48,48,0,0,1-96,0Zm128,0a8,8,0,0,0-16,0,64,64,0,0,1-128,0,8,8,0,0,0-16,0,80.11,80.11,0,0,0,72,79.6V240a8,8,0,0,0,16,0V207.6A80.11,80.11,0,0,0,208,128Z";

    private static void DrawAudio(DrawingContext dc, string name, bool disabled)
    {
        bool listIcon = name == "icon";
        Brush background = listIcon
            ? new SolidColorBrush(ParseColor("#1D1E1F"))
            : new LinearGradientBrush(ParseColor("#3D3E66"), ParseColor("#6264A7"), 90);
        dc.DrawRectangle(background, null, new Rect(0, 0, 144, 144));
        var fill = listIcon ? new SolidColorBrush(ParseColor("#DCDCDC")) : Brushes.White;
        var stroke = new Pen(fill, listIcon ? 11 : 8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        bool combined = name is "key" or "icon";
        dc.PushOpacity(disabled ? 0.3 : 1);
        if (name == "speaker" || combined)
        {
            if (combined) dc.PushTransform(new MatrixTransform(0.56, 0, 0, 0.56, -2, 32));
            dc.DrawGeometry(fill, null, Geometry.Parse(
                "M30,52 H45 L68,32 Q76,26 76,36 V108 Q76,118 68,112 L45,92 H30 Q22,92 22,84 V60 Q22,52 30,52 Z"));
            dc.DrawGeometry(null, stroke, Geometry.Parse("M91,54 Q107,72 91,90 M104,40 Q134,72 104,104"));
            if (combined) dc.Pop();
        }
        if (name == "headset" || combined)
        {
            if (combined) dc.PushTransform(new MatrixTransform(0.56, 0, 0, 0.56, 65, 32));
            dc.DrawGeometry(null, stroke, Geometry.Parse("M28,88 V70 A44,44 0 0 1 116,70 V88"));
            dc.DrawRoundedRectangle(fill, null, new Rect(24, 71, 27, 46), 10, 10);
            dc.DrawRoundedRectangle(fill, null, new Rect(93, 71, 27, 46), 10, 10);
            if (combined) dc.Pop();
        }
        dc.Pop();
    }
}
