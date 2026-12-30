#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2EnvironmentOptions2Extensions
{
    extension(ICoreWebView2EnvironmentOptions2 instance)
    {
        public bool ExclusiveUserDataFolderAccess
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ExclusiveUserDataFolderAccess(out var value).ThrowOnError();
                return value;
            }

            set
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.put_ExclusiveUserDataFolderAccess(value).ThrowOnError();
            }
        }
    }

    extension(IComObject<ICoreWebView2EnvironmentOptions2> instance)
    {
        public bool ExclusiveUserDataFolderAccess
        {
            get => (instance?.Object!).ExclusiveUserDataFolderAccess;
            set => (instance?.Object!).ExclusiveUserDataFolderAccess = value;
        }
    }
}
