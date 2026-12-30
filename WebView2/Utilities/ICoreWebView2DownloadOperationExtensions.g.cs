#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2DownloadOperationExtensions
{
    public static HRESULT Cancel(this ICoreWebView2DownloadOperation instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.Cancel().ThrowOnError(throwOnError);
    }

    public static HRESULT Pause(this ICoreWebView2DownloadOperation instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.Pause().ThrowOnError(throwOnError);
    }

    public static HRESULT Resume(this ICoreWebView2DownloadOperation instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.Resume().ThrowOnError(throwOnError);
    }

    public static HRESULT Cancel(this IComObject<ICoreWebView2DownloadOperation> instance, bool throwOnError = true) => Cancel(instance?.Object!, throwOnError);

    public static HRESULT Pause(this IComObject<ICoreWebView2DownloadOperation> instance, bool throwOnError = true) => Pause(instance?.Object!, throwOnError);

    public static HRESULT Resume(this IComObject<ICoreWebView2DownloadOperation> instance, bool throwOnError = true) => Resume(instance?.Object!, throwOnError);

    extension(ICoreWebView2DownloadOperation instance)
    {
        public string? Uri
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Uri(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public string? ContentDisposition
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ContentDisposition(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public string? MimeType
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_MimeType(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public long TotalBytesToReceive
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_TotalBytesToReceive(out var value).ThrowOnError();
                return value;
            }
        }

        public long BytesReceived
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_BytesReceived(out var value).ThrowOnError();
                return value;
            }
        }

        public string? EstimatedEndTime
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_EstimatedEndTime(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public string? ResultFilePath
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ResultFilePath(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public COREWEBVIEW2_DOWNLOAD_STATE State
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_State(out var value).ThrowOnError();
                return value;
            }
        }

        public COREWEBVIEW2_DOWNLOAD_INTERRUPT_REASON InterruptReason
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_InterruptReason(out var value).ThrowOnError();
                return value;
            }
        }

        public bool CanResume
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_CanResume(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2DownloadOperation> instance)
    {
        public string? Uri
        {
            get => (instance?.Object!).Uri;
        }

        public string? ContentDisposition
        {
            get => (instance?.Object!).ContentDisposition;
        }

        public string? MimeType
        {
            get => (instance?.Object!).MimeType;
        }

        public long TotalBytesToReceive
        {
            get => (instance?.Object!).TotalBytesToReceive;
        }

        public long BytesReceived
        {
            get => (instance?.Object!).BytesReceived;
        }

        public string? EstimatedEndTime
        {
            get => (instance?.Object!).EstimatedEndTime;
        }

        public string? ResultFilePath
        {
            get => (instance?.Object!).ResultFilePath;
        }

        public COREWEBVIEW2_DOWNLOAD_STATE State
        {
            get => (instance?.Object!).State;
        }

        public COREWEBVIEW2_DOWNLOAD_INTERRUPT_REASON InterruptReason
        {
            get => (instance?.Object!).InterruptReason;
        }

        public bool CanResume
        {
            get => (instance?.Object!).CanResume;
        }
    }
}
