using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class HtmlElement
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // מפתח -> ערך. השוואה לא תלוית רישיות בשמות מאפיינים
    public Dictionary<string, string> Attributes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public List<string> Classes { get; set; } = new List<string>();
    public string InnerHtml { get; set; } = string.Empty;

    public HtmlElement? Parent { get; private set; }
    public List<HtmlElement> Children { get; private set; } = new List<HtmlElement>();

    public HtmlElement() { }

    public HtmlElement(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public void AddChild(HtmlElement child)
    {
        if (child == null) throw new ArgumentNullException(nameof(child));
        if (child == this) throw new InvalidOperationException("איבר אינו יכול להיות הילד של עצמו.");
        if (child.Parent == this) return;

        child.Parent?.Children.Remove(child);

        child.Parent = this;
        Children.Add(child);
    }

    public void RemoveChild(HtmlElement child)
    {
        if (child == null) return;
        if (Children.Remove(child))
            child.Parent = null;
    }

    // צאצאים בלבד (לא כולל this) - BFS עם תור, ללא רקורסיה
    public IEnumerable<HtmlElement> Descendants()
    {
        var queue = new Queue<HtmlElement>();
        foreach (var child in Children)
            queue.Enqueue(child);

        while (queue.Count > 0)
        {
            var element = queue.Dequeue();
            yield return element;

            foreach (var child in element.Children)
                queue.Enqueue(child);
        }
    }

    public IEnumerable<HtmlElement> Ancestors()
    {
        var current = Parent;
        while (current != null)
        {
            yield return current;
            current = current.Parent;
        }
    }

    public List<HtmlElement> FindBySelector(Selector selector)
    {
        var results = new HashSet<HtmlElement>();
        if (selector != null)
            FindBySelectorRecursive(this, selector, results);
        return results.ToList();
    }

    private static void FindBySelectorRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
    {
        // צאצאים בלבד - לא כולל האלמנט עצמו
        var matched = element.Descendants().Where(selector.IsMatch).ToList();

        if (selector.Child == null)
        {
            foreach (var m in matched)
                results.Add(m);
            return;
        }

        foreach (var m in matched)
            FindBySelectorRecursive(m, selector.Child, results);
    }

    public void AddClass(string className)
    {
        if (!string.IsNullOrWhiteSpace(className) && !Classes.Contains(className))
            Classes.Add(className);
    }

    public void AddAttribute(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        Attributes[key] = value;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append('<').Append(Name);

        if (!string.IsNullOrEmpty(Id))
            sb.Append($" id=\"{Id}\"");

        if (Classes.Count > 0)
            sb.Append($" class=\"{string.Join(" ", Classes)}\"");

        foreach (var attr in Attributes)
            sb.Append($" {attr.Key}=\"{attr.Value}\"");

        // self-closing רק אם זו תגית void אמיתית
        if (HtmlHelper.Instance.IsSelfClosing(Name))
        {
            sb.Append(" />");
            return sb.ToString();
        }

        sb.Append('>');
        sb.Append(InnerHtml);

        foreach (var child in Children)
            sb.Append(child.ToString());

        sb.Append("</").Append(Name).Append('>');
        return sb.ToString();
    }
}