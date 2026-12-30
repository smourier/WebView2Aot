#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2DiagnosticReceivedEventArgsExtensions
{
    extension(ICoreWebView2DiagnosticReceivedEventArgs instance)
    {
        public COREWEBVIEW2_DIAGNOSTIC_CATEGORY Category
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Category(out var value).ThrowOnError();
                return value;
            }
        }

        public string? DetailsAsJson
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_DetailsAsJson(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public COREWEBVIEW2_DIAGNOSTIC_SCOPE Scope
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Scope(out var value).ThrowOnError();
                return value;
            }
        }

        public long Timestamp
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Timestamp(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2DiagnosticReceivedEventArgs> instance)
    {
        public COREWEBVIEW2_DIAGNOSTIC_CATEGORY Category
        {
            get => (instance?.Object!).Category;
        }

        public string? DetailsAsJson
        {
            get => (instance?.Object!).DetailsAsJson;
        }

        public COREWEBVIEW2_DIAGNOSTIC_SCOPE Scope
        {
            get => (instance?.Object!).Scope;
        }

        public long Timestamp
        {
            get => (instance?.Object!).Timestamp;
        }
    }
}
