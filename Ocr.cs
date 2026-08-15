using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace SnapShelf;

static class Ocr
{
    /// <summary>
    /// On-device OCR via the built-in Windows engine. Returns "" when no
    /// language pack with OCR support is installed.
    /// </summary>
    public static async Task<string> Recognize(string path)
    {
        var engine = OcrEngine.TryCreateFromUserProfileLanguages();
        if (engine == null) return "";

        using var stream = File.OpenRead(path);
        var decoder = await BitmapDecoder.CreateAsync(stream.AsRandomAccessStream());
        using var bitmap = await decoder.GetSoftwareBitmapAsync();
        var result = await engine.RecognizeAsync(bitmap);
        return string.Join(Environment.NewLine, result.Lines.Select(l => l.Text));
    }
}
