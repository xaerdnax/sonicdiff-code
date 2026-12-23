namespace SonicDiff.Showcase;

public sealed class LocalizationService
{
    private static readonly IReadOnlyDictionary<string, string> English = new Dictionary<string, string>
    {
        ["Analyze"] = "Analyze",
        ["Inspector"] = "Spectral inspector",
        ["Verified"] = "Verified",
        ["Upscaled"] = "Upscaled",
        ["Duplicate"] = "Duplicate",
        ["Library"] = "Audio library"
    };

    private static readonly IReadOnlyDictionary<string, string> Polish = new Dictionary<string, string>
    {
        ["Analyze"] = "Analizuj",
        ["Inspector"] = "Inspektor widma",
        ["Verified"] = "Zweryfikowany",
        ["Upscaled"] = "Przeskalowany",
        ["Duplicate"] = "Duplikat",
        ["Library"] = "Biblioteka audio"
    };

    public bool IsPolish { get; private set; } = true;
    public IReadOnlyDictionary<string, string> Text => IsPolish ? Polish : English;

    public void Toggle() => IsPolish = !IsPolish;
}
