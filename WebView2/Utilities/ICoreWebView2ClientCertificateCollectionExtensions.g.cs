#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2ClientCertificateCollectionExtensions
{
    public static IComObject<ICoreWebView2ClientCertificate>? GetValueAtIndex(this ICoreWebView2ClientCertificateCollection instance, uint index)
    {
        ArgumentNullException.ThrowIfNull(instance);

        IComObject<ICoreWebView2ClientCertificate>? value;
        instance.GetValueAtIndex(index, out var valueNative).ThrowOnError();
        value = valueNative != null ? new ComObject<ICoreWebView2ClientCertificate>(valueNative) : null;
        return value;
    }

    public static IReadOnlyList<IComObject<ICoreWebView2ClientCertificate>> ToList(this ICoreWebView2ClientCertificateCollection instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var list = new List<IComObject<ICoreWebView2ClientCertificate>>();
        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ClientCertificate>(itemNative) : null)!;
            list.Add(item);
        }

        return list;
    }

    public static void ForEach(this ICoreWebView2ClientCertificateCollection instance, Action<IComObject<ICoreWebView2ClientCertificate>> action)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(action);

        instance.get_Count(out var count).ThrowOnError();
        for (var i = 0; i < count; i++)
        {
            instance.GetValueAtIndex((uint)i, out var itemNative).ThrowOnError();
            var item = (itemNative != null ? new ComObject<ICoreWebView2ClientCertificate>(itemNative) : null)!;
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

    public static IComObject<ICoreWebView2ClientCertificate>? GetValueAtIndex(this IComObject<ICoreWebView2ClientCertificateCollection> instance, uint index) => GetValueAtIndex(instance?.Object!, index);

    public static IReadOnlyList<IComObject<ICoreWebView2ClientCertificate>> ToList(this IComObject<ICoreWebView2ClientCertificateCollection> instance) => ToList(instance?.Object!);

    public static void ForEach(this IComObject<ICoreWebView2ClientCertificateCollection> instance, Action<IComObject<ICoreWebView2ClientCertificate>> action) => ForEach(instance?.Object!, action);

    extension(ICoreWebView2ClientCertificateCollection instance)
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

    extension(IComObject<ICoreWebView2ClientCertificateCollection> instance)
    {
        public uint Count
        {
            get => (instance?.Object!).Count;
        }
    }
}
