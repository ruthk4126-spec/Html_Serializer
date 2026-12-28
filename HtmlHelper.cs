using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class HtmlHelper
{
    private static readonly Lazy<HtmlHelper> _lazy = new(() => new HtmlHelper());
    public static HtmlHelper Instance => _lazy.Value;

    public string[] AllTags { get; }
    public string[] SelfClosingTags { get; }
    public List<string> MessageList { get; } = new List<string>();

    private HtmlHelper()
    {
        MessageList.Add("מתחיל טעינת תגיות");

        AllTags = LoadTags("HtmlTags.json");
        MessageList.Add($"נטענו {AllTags.Length} תגיות");

        SelfClosingTags = LoadTags("HtmlVoidTags.json");
        MessageList.Add($"נטענו {SelfClosingTags.Length} תגיות ללא סגירה");

        MessageList.Add("הטעינה הסתיימה");
    }

    private string[] LoadTags(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", fileName);

        if (!File.Exists(path))
        {
            MessageList.Add($"שגיאה: הקובץ {fileName} לא נמצא");
            return Array.Empty<string>();
        }

        var json = File.ReadAllText(path);
        var tags = JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();

        return tags.Select(t => t.Trim()).Where(t => t.Length > 0).ToArray();
    }

    public bool IsTag(string name) =>
        AllTags.Contains(name, StringComparer.OrdinalIgnoreCase);

    public bool IsSelfClosing(string name) =>
        SelfClosingTags.Contains(name, StringComparer.OrdinalIgnoreCase);
}