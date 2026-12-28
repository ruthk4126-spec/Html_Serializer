using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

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

    /// <summary>
    /// ממיר מחרוזת שאילתה (למשל "div #main .item") לעץ סלקטורים.
    /// מחזיר את הסלקטור הראשון - לא עטיפה ריקה.
    /// </summary>
    public static Selector Parse(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("שאילתה ריקה", nameof(query));

        var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Selector? first = null;
        Selector? current = null;

        foreach (var part in parts)
        {
            var selector = new Selector();

            // פיצול לפי # ו-. תוך שמירת המפריד
            var pieces = Regex.Split(part, "(?=[#.])").Where(p => p.Length > 0);

            foreach (var piece in pieces)
            {
                if (piece.StartsWith("#"))
                {
                    var id = piece.Substring(1);
                    if (id.Length > 0) selector.Id = id;
                }
                else if (piece.StartsWith("."))
                {
                    var cls = piece.Substring(1);
                    if (cls.Length > 0) selector.Classes.Add(cls);
                }
                else if (HtmlHelper.Instance.IsTag(piece))
                {
                    selector.TagName = piece;
                }
            }

            if (current == null)
            {
                first = selector;
                current = selector;
            }
            else
            {
                current.AddChild(selector);
                current = selector;
            }
        }

        return first!;
    }

    public bool IsMatch(HtmlElement element)
    {
        if (TagName != null && !string.Equals(element.Name, TagName, StringComparison.OrdinalIgnoreCase))
            return false;

        if (Id != null && !string.Equals(element.Id, Id, StringComparison.Ordinal))
            return false;

        foreach (var className in Classes)
        {
            if (!element.Classes.Contains(className, StringComparer.Ordinal))
                return false;
        }

        return true;
    }
}