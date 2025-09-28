using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections;
using System.Reflection;

namespace Sportify.Api.Filters;

public sealed class UtcDateTimeInputFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        foreach (var key in context.ActionArguments.Keys.ToList())
        {
            var arg = context.ActionArguments[key];
            if (arg is null) continue;

            context.ActionArguments[key] = NormalizeObject(arg);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }

    private static object NormalizeObject(object obj)
    {
        var type = obj.GetType();

        if (type == typeof(DateTime))
        {
            var dt = (DateTime)obj;
            return NormalizeDateTime(dt);
        }

        if (type == typeof(DateTime?))
        {
            var ndt = (DateTime?)obj;
            return ndt.HasValue ? NormalizeDateTime(ndt.Value) : ndt;
        }

        if (type.IsPrimitive || type == typeof(string) || type == typeof(decimal) ||
            type == typeof(DateOnly) || type == typeof(TimeOnly))
        {
            return obj;
        }
        if (obj is IEnumerable enumerable && type != typeof(string))
        {
            if (type.IsArray)
            {
                var list = ((IEnumerable)obj).Cast<object?>().Select(x => x == null ? null : NormalizeObject(x)).ToArray();
                return list;
            }

            if (type.IsGenericType)
            {
                var itemType = type.GetGenericArguments().First();
                if (typeof(IList).IsAssignableFrom(type))
                {
                    var list = (IList)Activator.CreateInstance(type)!;
                    foreach (var item in enumerable)
                        list.Add(item == null ? null : NormalizeObject(item));

                    return list;
                }
            }
        }

        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.CanRead && p.CanWrite);

        foreach (var p in props)
        {
            var pt = p.PropertyType;
            var val = p.GetValue(obj);

            if (val is null) continue;

            if (pt == typeof(DateTime))
            {
                p.SetValue(obj, NormalizeDateTime((DateTime)val));
            }
            else if (pt == typeof(DateTime?))
            {
                var ndt = (DateTime?)val;
                if (ndt.HasValue) p.SetValue(obj, (DateTime?)NormalizeDateTime(ndt.Value));
            }
            else if (!pt.IsPrimitive && pt != typeof(string) && pt != typeof(decimal) &&
                     pt != typeof(DateOnly) && pt != typeof(TimeOnly))
            {
                p.SetValue(obj, NormalizeObject(val));
            }
        }

        return obj;
    }

    private static DateTime NormalizeDateTime(DateTime dt)
    {
        if (dt.Kind == DateTimeKind.Utc) return dt;
        var local = dt.Kind == DateTimeKind.Local ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Local);
        return local.ToUniversalTime();
    }
}
