#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2ProcessExtendedInfoCollectionExtensions
{
    public static IComObject<ICoreWebView2ProcessExtendedInfo>? GetValueAtIndex(this ICoreWebView2ProcessExtendedInfoCollection instance, uint index)
    {
        ArgumentNullException.ThrowIfNull(instance);

        IComObject<ICoreWebView2ProcessExtendedInfo>? value;
        instance.GetValueAtIndex(index, out var valueNative).ThrowOnError();
        value = valueNative != null ? new ComObject<ICoreWebView2ProcessExtendedInfo>(valueNative) : null;
        return value;
    }

    public static IReadOnlyList<IComObject<ICoreWebView2ProcessExtendedInfo>> ToList(this ICoreWebView2ProcessExtendedInfoCollection instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<IComObject<ICoreWebView2ProcessExtendedInfo>>();
        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ProcessExtendedInfo>(itemNative) : null)!;
            list.Add(item);
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2ProcessExtendedInfoCollection instance, Action<IComObject<ICoreWebView2ProcessExtendedInfo>> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ProcessExtendedInfo>(itemNative) : null)!;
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

    public static IComObject<ICoreWebView2ProcessExtendedInfo>? GetValueAtIndex(this IComObject<ICoreWebView2ProcessExtendedInfoCollection> instance, uint index) => GetValueAtIndex(instance?.Object!, index);

    public static IReadOnlyList<IComObject<ICoreWebView2ProcessExtendedInfo>> ToList(this IComObject<ICoreWebView2ProcessExtendedInfoCollection> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2ProcessExtendedInfoCollection> instance, Action<IComObject<ICoreWebView2ProcessExtendedInfo>> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2ProcessExtendedInfoCollection instance)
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

    extension(IComObject<ICoreWebView2ProcessExtendedInfoCollection> instance)
    {
        public uint Count
        {
            get => (instance?.Object!).Count;
        }
    }
}
