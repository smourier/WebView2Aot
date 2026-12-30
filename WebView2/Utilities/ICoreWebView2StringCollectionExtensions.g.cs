#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2StringCollectionExtensions
{
    public static string? GetValueAtIndex(this ICoreWebView2StringCollection instance, uint index)
    {
        ArgumentNullException.ThrowIfNull(instance);

        string? value;
        instance.GetValueAtIndex(index, out var valueNative).ThrowOnError();
        value = valueNative.ToStringAndDispose();
        return value;
    }

    public static IReadOnlyList<string?> ToList(this ICoreWebView2StringCollection instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<string?>();
        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = itemNative.ToStringAndDispose();
            list.Add(item);
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2StringCollection instance, Action<string?> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = itemNative.ToStringAndDispose();
            action(item);
        }
    }

    public static string? GetValueAtIndex(this IComObject<ICoreWebView2StringCollection> instance, uint index) => GetValueAtIndex(instance?.Object!, index);

    public static IReadOnlyList<string?> ToList(this IComObject<ICoreWebView2StringCollection> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2StringCollection> instance, Action<string?> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2StringCollection instance)
    {
        public uint Count
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Count(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2StringCollection> instance)
    {
        public uint Count
        {
            get => (instance?.Object!).Count;
        }
    }
}
