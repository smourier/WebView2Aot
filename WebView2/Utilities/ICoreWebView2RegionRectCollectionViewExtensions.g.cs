#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2RegionRectCollectionViewExtensions
{
    public static RECT GetValueAtIndex(this ICoreWebView2RegionRectCollectionView instance, uint index)
    {
        ArgumentNullException.ThrowIfNull(instance);

        RECT value;
        instance.GetValueAtIndex(index, out value).ThrowOnError();
        return value;
    }

    public static IReadOnlyList<RECT> ToList(this ICoreWebView2RegionRectCollectionView instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<RECT>();
        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var item).ThrowOnError();
            list.Add(item);
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2RegionRectCollectionView instance, Action<RECT> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var item).ThrowOnError();
            action(item);
        }
    }

    public static RECT GetValueAtIndex(this IComObject<ICoreWebView2RegionRectCollectionView> instance, uint index) => GetValueAtIndex(instance?.Object!, index);

    public static IReadOnlyList<RECT> ToList(this IComObject<ICoreWebView2RegionRectCollectionView> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2RegionRectCollectionView> instance, Action<RECT> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2RegionRectCollectionView instance)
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

    extension(IComObject<ICoreWebView2RegionRectCollectionView> instance)
    {
        public uint Count
        {
            get => (instance?.Object!).Count;
        }
    }
}
