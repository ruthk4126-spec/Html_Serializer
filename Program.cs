using System.Text.RegularExpressions;

// ==== הורדת ה-HTML ====
var html = await Load("https://example.com");

// ==== פיצול לחלקים ====
var cleanHtml = new Regex(@"\s+").Replace(html, " ");

// הסרת הערות HTML - אחרת שאריות שלהן דולפות ל-InnerHtml
cleanHtml = Regex.Replace(cleanHtml, "<!--.*?-->", " ", RegexOptions.Singleline);

// שמירת תוכן script/style/textarea/title לפני הפיצול - אחרת '<' שבתוכם שובר את המבנה
var rawBlocks = new Dictionary<string, string>();
var rawRegex = new Regex(@"<(script|style|textarea|title)\b([^>]*)>(.*?)</\1\s*>",
    RegexOptions.IgnoreCase | RegexOptions.Singleline);

cleanHtml = rawRegex.Replace(cleanHtml, m =>
{
    var key = $"@@RAW{rawBlocks.Count}@@";
    rawBlocks[key] = m.Groups[3].Value;
    return $"<{m.Groups[1].Value}{m.Groups[2].Value}>{key}</{m.Groups[1].Value}>";
});

var htmlLines = new Regex("<(.*?)>").Split(cleanHtml).Where(s => s.Length > 0).ToList();

var helper = HtmlHelper.Instance;

// ==== בניית העץ ====
var root = new HtmlElement { Name = "root" };
var current = root;

foreach (var line in htmlLines)
{
    var trimmed = line.Trim();
    if (trimmed.Length == 0) continue;

    // הצהרות: <!doctype>, <?xml ... ?>
    if (trimmed.StartsWith("!") || trimmed.StartsWith("?")) continue;

    // סוף ה-HTML
    if (trimmed.Equals("/html", StringComparison.OrdinalIgnoreCase)) break;

    // תגית סגירה
    if (trimmed.StartsWith("/"))
    {
        var closingName = trimmed.Substring(1).Trim();

        // תגית סגירה של void - מתעלמים
        if (helper.IsSelfClosing(closingName)) continue;

        current = current.Parent ?? root;
        continue;
    }

    // שם התגית = המילה הראשונה
    var tagName = trimmed.Split(' ')[0].TrimEnd('/');

    // לא תגית מוכרת - טקסט פנימי
    if (!helper.IsTag(tagName))
    {
        current.InnerHtml += trimmed;
        continue;
    }

    // תגית חדשה
    var element = new HtmlElement { Name = tagName };

    var rest = trimmed.Substring(tagName.Length).Trim();
    var attrMatches = new Regex("([^\\s=/>]+)(?:\\s*=\\s*(?:\"([^\"]*)\"|'([^']*)'|([^\\s>]*)))?")
        .Matches(rest);

    foreach (Match m in attrMatches)
    {
        var key = m.Groups[1].Value;
        var value = m.Groups[2].Success ? m.Groups[2].Value
                  : m.Groups[3].Success ? m.Groups[3].Value
                  : m.Groups[4].Success ? m.Groups[4].Value
                  : string.Empty;

        if (key.Equals("id", StringComparison.OrdinalIgnoreCase))
            element.Id = value;
        else if (key.Equals("class", StringComparison.OrdinalIgnoreCase))
            element.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        else
            element.Attributes[key] = value;
    }

    current.AddChild(element);

    // תגית שסוגרת את עצמה
    if (helper.IsSelfClosing(tagName) || trimmed.EndsWith("/"))
        continue;

    current = element;
}

// החזרת התוכן הגולמי של script/style/textarea/title למקומו
foreach (var el in root.Descendants())
{
    if (!string.IsNullOrEmpty(el.InnerHtml) && rawBlocks.TryGetValue(el.InnerHtml.Trim(), out var raw))
        el.InnerHtml = raw;
}

Console.WriteLine(root.ToString());

// ==== בדיקות ====
var tests = new[] { "p", "body p", "html body p", "div", "div p", "#main", ".class-name" };
foreach (var q in tests)
{
    var r = root.FindBySelector(Selector.Parse(q));
    Console.WriteLine($"{q,-20} → {r.Count}");
}

Console.ReadLine();

async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();

    client.DefaultRequestHeaders.Add("User-Agent",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}