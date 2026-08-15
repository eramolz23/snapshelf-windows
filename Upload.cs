namespace SnapShelf;

static class Upload
{
    // Same host the Mac version uses: no-auth, 72-hour expiry.
    const string Endpoint = "https://litterbox.catbox.moe/resources/internals/api.php";
    static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(60) };

    public static async Task<string> ToLitterbox(string path)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent("fileupload"), "reqtype" },
            { new StringContent("72h"), "time" },
            { new ByteArrayContent(await File.ReadAllBytesAsync(path)), "fileToUpload", Path.GetFileName(path) },
        };
        var response = await Client.PostAsync(Endpoint, form);
        response.EnsureSuccessStatusCode();
        string url = (await response.Content.ReadAsStringAsync()).Trim();
        if (!url.StartsWith("http")) throw new InvalidOperationException(url);
        return url;
    }
}
