using System.Collections.Generic;

public class Selector
{
    public string? TagName { get; set; }
    public string? Id { get; set; }
    public List<string> Classes { get; set; } = new List<string>();

    public Selector? Parent { get; private set; }
    public Selector? Child { get; private set; }

    public void AddChild(Selector child)
    {
        if (child == null) return;

        Child = child;
        child.Parent = this;
    }
    public static Selector Parse(string query)
    {
        var root = new Selector();
        var current = new Selector();
        root.AddChild(current);

        var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < parts.Length; i++)
        {
            var pieces = System.Text.RegularExpressions.Regex
                .Split(parts[i], "(?=[#.])")
                .Where(p => p.Length > 0);

            foreach (var piece in pieces)
            {
                if (piece.StartsWith("#"))
                    current.Id = piece.Substring(1);
                else if (piece.StartsWith("."))
                    current.Classes.Add(piece.Substring(1));
                else if (HtmlHelper.Instance.AllTags.Contains(piece))
                    current.TagName = piece;
            }

            // רק אם יש עוד שלב — יוצרים בן חדש
            if (i < parts.Length - 1)
            {
                var next = new Selector();
                current.AddChild(next);
                current = next;
            }
        }

        return root;
    }
    public bool IsMatch(HtmlElement element)
    {
        if (TagName != null && element.Name != TagName)
            return false;

        if (Id != null && element.Id != Id)
            return false;

        foreach (var className in Classes)
        {
            if (!element.Classes.Contains(className))
                return false;
        }

        return true;
    }
    
    

    
    }
