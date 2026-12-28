using System.Text.RegularExpressions;

// ==== הורדת ה-HTML ====
var html = await Load("https://example.com");

// ==== פיצול לחלקים ====
var cleanHtml = new Regex("\\s+").Replace(html, " ");
var htmlLines = new Regex("<(.*?)>").Split(cleanHtml).Where(s => s.Length > 0);

var helper = HtmlHelper.Instance;

// ==== בניית העץ ====
var root = new HtmlElement { Name = "root" };
var current = root;

foreach (var line in htmlLines)
{
    var trimmed = line.Trim();

    // דילוג על ריק ועל <!doctype>
    if (trimmed.Length == 0 || trimmed.StartsWith("!")) continue;

    // סוף ה-HTML
    if (trimmed == "/html") break;

    // תגית סגירה — חוזרים להורה
    if (trimmed.StartsWith("/"))
    {
        current = current.Parent ?? root;
        continue;
    }

    // שם התגית = המילה הראשונה
    var tagName = trimmed.Split(' ')[0];

    // לא תגית מוכרת — טקסט פנימי
    if (!helper.AllTags.Contains(tagName))
    {
        current.InnerHtml += trimmed;
        continue;
    }

    // תגית חדשה
    var element = new HtmlElement { Name = tagName };

    var rest = trimmed.Substring(tagName.Length).Trim();
    var attrMatches = new Regex("([^\\s=]+)=(?:\"([^\"]*)\"|([^\\s>]*))").Matches(rest);

    foreach (Match m in attrMatches)
    {
        var key = m.Groups[1].Value;
        var value = m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value;

        if (key == "id")
            element.Id = value;
        else if (key == "class")
            element.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        else
            element.Attributes.Add($"{key}=\"{value}\"");
    }

    current.AddChild(element);

    // תגית שסוגרת את עצמה — לא נכנסים פנימה
    var isSelfClosing = helper.SelfClosingTags.Contains(tagName)
                        || trimmed.TrimEnd().EndsWith("/");

    if (!isSelfClosing)
        current = element;
}
Console.WriteLine(root.ToString());

var tests = new[] { "p", "body p", "html body p", "div" };
foreach (var q in tests)
{
    var r = root.FindBySelector(Selector.Parse(q).Child);
    Console.WriteLine($"{q,-15} → {r.Count}");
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