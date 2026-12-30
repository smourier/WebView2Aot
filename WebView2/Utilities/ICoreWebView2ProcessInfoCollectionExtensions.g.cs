#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2ProcessInfoCollectionExtensions
{
    public static IComObject<ICoreWebView2ProcessInfo>? GetValueAtIndex(this ICoreWebView2ProcessInfoCollection instance, uint index)
    {
        ArgumentNullException.ThrowIfNull(instance);

        IComObject<ICoreWebView2ProcessInfo>? value;
        instance.GetValueAtIndex(index, out var valueNative).ThrowOnError();
        value = valueNative != null ? new ComObject<ICoreWebView2ProcessInfo>(valueNative) : null;
        return value;
    }

    public static IReadOnlyList<IComObject<ICoreWebView2ProcessInfo>> ToList(this ICoreWebView2ProcessInfoCollection instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<IComObject<ICoreWebView2ProcessInfo>>();
        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ProcessInfo>(itemNative) : null)!;
            list.Add(item);
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2ProcessInfoCollection instance, Action<IComObject<ICoreWebView2ProcessInfo>> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ProcessInfo>(itemNative) : null)!;
            try
            {
                action(item);
            }
            finally
            {
                item?.Dispose();
            }
        }
    }

    public static IComObject<ICoreWebView2ProcessInfo>? GetValueAtIndex(this IComObject<ICoreWebView2ProcessInfoCollection> instance, uint index) => GetValueAtIndex(instance?.Object!, index);

    public static IReadOnlyList<IComObject<ICoreWebView2ProcessInfo>> ToList(this IComObject<ICoreWebView2ProcessInfoCollection> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2ProcessInfoCollection> instance, Action<IComObject<ICoreWebView2ProcessInfo>> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2ProcessInfoCollection instance)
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

    extension(IComObject<ICoreWebView2ProcessInfoCollection> instance)
    {
        public uint Count
        {
            get => (instance?.Object!).Count;
        }
    }
}
