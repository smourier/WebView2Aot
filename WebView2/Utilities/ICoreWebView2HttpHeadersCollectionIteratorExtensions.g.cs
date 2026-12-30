#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2HttpHeadersCollectionIteratorExtensions
{
    public static HRESULT GetCurrentHeader(this ICoreWebView2HttpHeadersCollectionIterator instance, out string? name, out string? value, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var hr = instance.GetCurrentHeader(out var nameNative, out var valueNative).ThrowOnError(throwOnError);
        name = nameNative.ToStringAndDispose();
        value = valueNative.ToStringAndDispose();
        return hr;
    }

    public static bool MoveNext(this ICoreWebView2HttpHeadersCollectionIterator instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        bool hasNext;
        instance.MoveNext(out var hasNextNative).ThrowOnError();
        hasNext = hasNextNative;
        return hasNext;
    }

    public static IReadOnlyList<KeyValuePair<string?, string?>> ToList(this ICoreWebView2HttpHeadersCollectionIterator instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<KeyValuePair<string?, string?>>();
        while (true)
        {
            instance.get_HasCurrentHeader(out var hasCurrent).ThrowOnError();
            if (!hasCurrent)
                break;

            instance.GetCurrentHeader(out var item0Native, out var item1Native).ThrowOnError();
            var item = new KeyValuePair<string?, string?>(item0Native.ToStringAndDispose(), item1Native.ToStringAndDispose());
            list.Add(item);

            instance.MoveNext(out var hasNext).ThrowOnError();
            if (!hasNext)
                break;
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2HttpHeadersCollectionIterator instance, Action<KeyValuePair<string?, string?>> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        while (true)
        {
            instance.get_HasCurrentHeader(out var hasCurrent).ThrowOnError();
            if (!hasCurrent)
                break;

            instance.GetCurrentHeader(out var item0Native, out var item1Native).ThrowOnError();
            var item = new KeyValuePair<string?, string?>(item0Native.ToStringAndDispose(), item1Native.ToStringAndDispose());
            action(item);

            instance.MoveNext(out var hasNext).ThrowOnError();
            if (!hasNext)
                break;
        }
    }

    public static HRESULT GetCurrentHeader(this IComObject<ICoreWebView2HttpHeadersCollectionIterator> instance, out string? name, out string? value, bool throwOnError = true) => GetCurrentHeader(instance?.Object!, out name, out value, throwOnError);

    public static bool MoveNext(this IComObject<ICoreWebView2HttpHeadersCollectionIterator> instance) => MoveNext(instance?.Object!);

    public static IReadOnlyList<KeyValuePair<string?, string?>> ToList(this IComObject<ICoreWebView2HttpHeadersCollectionIterator> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2HttpHeadersCollectionIterator> instance, Action<KeyValuePair<string?, string?>> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2HttpHeadersCollectionIterator instance)
    {
        public bool HasCurrentHeader
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_HasCurrentHeader(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2HttpHeadersCollectionIterator> instance)
    {
        public bool HasCurrentHeader
        {
            get => (instance?.Object!).HasCurrentHeader;
        }
    }
}
