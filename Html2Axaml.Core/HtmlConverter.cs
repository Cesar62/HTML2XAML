using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System.Xml.Linq;

namespace Html2Axaml.Core;

public static class HtmlConverter
{
    static readonly XNamespace Ns = "https://github.com/avaloniaui";
    static readonly XNamespace X =
    "http://schemas.microsoft.com/winfx/2006/xaml";
    public static string Convert(string html)
    {
        var dom = new HtmlParser().ParseDocument(html);
        var panel = new XElement(Ns + "ScrollViewer",
        new XAttribute("Margin", "16"));
        foreach (var child in dom.Body!.Children)
            panel.Add(ConvertElement(child));
        var window = new XElement(Ns + "Window",
        new XAttribute(XNamespace.Xmlns + "x", X),
        new XAttribute("Title", string.IsNullOrWhiteSpace(dom.Title) ?
        "App" : dom.Title),
        new XAttribute("Width", "800"),
        new XAttribute("Height", "600"),
        panel);
        return window.ToString();
    }
    static XElement ConvertElement(IElement el)
    {
        switch (el.LocalName)
        {
            case "h1": return Text(el, 28, "Bold");
            case "h2": return Text(el, 22, "Bold");
            case "p":
            case "span": return Text(el, 14, "Normal");
            case "button":
                return new XElement(Ns + "Button",
                new XAttribute("Content", el.TextContent.Trim()));
            case "input":
                return new XElement(Ns + "TextBox",
                new XAttribute("Watermark",
                el.GetAttribute("placeholder") ?? ""));
            default:
                if (el.Children.Length == 0)
                    return Text(el, 14, "Normal");
                var container = new XElement(Ns + "StackPanel",
                new XAttribute("Spacing", "8"));
                foreach (var child in el.Children)
                    container.Add(ConvertElement(child));
                return container;
        }
    }
    static XElement Text(IElement el, int size, string weight) =>
    new(Ns + "TextBlock",
    new XAttribute("Text", el.TextContent.Trim()),
    new XAttribute("FontSize", size),
    new XAttribute("FontWeight", weight));
}