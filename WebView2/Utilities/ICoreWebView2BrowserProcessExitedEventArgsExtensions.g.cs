#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2BrowserProcessExitedEventArgsExtensions
{
    extension(ICoreWebView2BrowserProcessExitedEventArgs instance)
    {
        public COREWEBVIEW2_BROWSER_PROCESS_EXIT_KIND BrowserProcessExitKind
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_BrowserProcessExitKind(out var value).ThrowOnError();
                return value;
            }
        }

        public uint BrowserProcessId
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_BrowserProcessId(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2BrowserProcessExitedEventArgs> instance)
    {
        public COREWEBVIEW2_BROWSER_PROCESS_EXIT_KIND BrowserProcessExitKind
        {
            get => (instance?.Object!).BrowserProcessExitKind;
        }

        public uint BrowserProcessId
        {
            get => (instance?.Object!).BrowserProcessId;
        }
    }
}
