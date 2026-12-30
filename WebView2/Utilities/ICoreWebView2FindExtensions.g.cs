#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2FindExtensions
{
    public static Task StartAsync(this ICoreWebView2Find instance, ICoreWebView2FindOptions options)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var tcs = new TaskCompletionSource();
        var hr = instance.Start(options, new CoreWebView2FindStartCompletedHandler(errorCode =>
        {
            if (errorCode.IsError)
            {
                tcs.TrySetException(Marshal.GetExceptionForHR(errorCode)!);
                return;
            }

            tcs.TrySetResult();
        }));

        if (hr.IsError)
        {
            tcs.TrySetException(Marshal.GetExceptionForHR(hr)!);
        }

        return tcs.Task;
    }

    public static HRESULT FindNext(this ICoreWebView2Find instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.FindNext().ThrowOnError(throwOnError);
    }

    public static HRESULT FindPrevious(this ICoreWebView2Find instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.FindPrevious().ThrowOnError(throwOnError);
    }

    public static HRESULT Stop(this ICoreWebView2Find instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.Stop().ThrowOnError(throwOnError);
    }

    public static Task StartAsync(this IComObject<ICoreWebView2Find> instance, IComObject<ICoreWebView2FindOptions> options) => StartAsync(instance?.Object!, options?.Object!);

    public static HRESULT FindNext(this IComObject<ICoreWebView2Find> instance, bool throwOnError = true) => FindNext(instance?.Object!, throwOnError);

    public static HRESULT FindPrevious(this IComObject<ICoreWebView2Find> instance, bool throwOnError = true) => FindPrevious(instance?.Object!, throwOnError);

    public static HRESULT Stop(this IComObject<ICoreWebView2Find> instance, bool throwOnError = true) => Stop(instance?.Object!, throwOnError);

    extension(ICoreWebView2Find instance)
    {
        public int ActiveMatchIndex
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ActiveMatchIndex(out var value).ThrowOnError();
                return value;
            }
        }

        public int MatchCount
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_MatchCount(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2Find> instance)
    {
        public int ActiveMatchIndex
        {
            get => (instance?.Object!).ActiveMatchIndex;
        }

        public int MatchCount
        {
            get => (instance?.Object!).MatchCount;
        }
    }
}
