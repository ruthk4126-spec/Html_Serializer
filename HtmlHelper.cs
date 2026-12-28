using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class HtmlHelper
{
    private static readonly HtmlHelper _instance = new HtmlHelper();
    public static HtmlHelper Instance => _instance;

    public string[] AllTags { get; }
    public string[] SelfClosingTags { get; }
    public List<string> MessagList { get; } = new List<string>();

    private HtmlHelper()
    {
        MessagList.Add("מתחיל טעינת תגיות");

        AllTags = LoadTags("HtmlTags.json");
        MessagList.Add($"נטענו {AllTags.Length} תגיות");

        SelfClosingTags = LoadTags("HtmlVoidTags.json");
        MessagList.Add($"נטענו {SelfClosingTags.Length} תגיות ללא סגירה");

        MessagList.Add("הטעינה הסתיימה");
    }

    private string[] LoadTags(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", fileName);

        if (!File.Exists(path))
        {
            MessagList.Add($"שגיאה: הקובץ {fileName} לא נמצא");
            return Array.Empty<string>();
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();
    }
}