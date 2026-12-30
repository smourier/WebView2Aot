#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2DOMContentLoadedEventArgsExtensions
{
    extension(ICoreWebView2DOMContentLoadedEventArgs instance)
    {
        public ulong NavigationId
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_NavigationId(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2DOMContentLoadedEventArgs> instance)
    {
        public ulong NavigationId
        {
            get => (instance?.Object!).NavigationId;
        }
    }
}
