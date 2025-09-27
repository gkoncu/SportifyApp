using System;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Sportify.WebMVC.HtmlHelpers;

public static class LocalDateTimeExtensions
{
    private const string DefaultFormat = "dd.MM.yyyy HH:mm";

    public static IHtmlContent LocalDateTime(this IHtmlHelper html, DateTime utc, string? format = null)
    {
        var local = ToLocal(utc);
        var text = local.ToString(string.IsNullOrWhiteSpace(format) ? DefaultFormat : format);
        return new HtmlString(text);
    }

    public static IHtmlContent LocalDateTimeOrDash(this IHtmlHelper html, DateTime? utc, string? format = null, string dash = "-")
    {
        if (utc is null) return new HtmlString(dash);
        var local = ToLocal(utc.Value);
        var text = local.ToString(string.IsNullOrWhiteSpace(format) ? DefaultFormat : format);
        return new HtmlString(text);
    }

    private static DateTime ToLocal(DateTime dt)
    {
        var normalized = dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        return normalized.ToLocalTime();
    }
}
