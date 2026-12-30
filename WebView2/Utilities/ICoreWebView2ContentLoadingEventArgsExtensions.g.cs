#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2ContentLoadingEventArgsExtensions
{
    extension(ICoreWebView2ContentLoadingEventArgs instance)
    {
        public bool IsErrorPage
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_IsErrorPage(out var value).ThrowOnError();
                return value;
            }
        }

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

    extension(IComObject<ICoreWebView2ContentLoadingEventArgs> instance)
    {
        public bool IsErrorPage
        {
            get => (instance?.Object!).IsErrorPage;
        }

        public ulong NavigationId
        {
            get => (instance?.Object!).NavigationId;
        }
    }
}
