#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2NotificationReceivedEventArgsExtensions
{
    public static IComObject<ICoreWebView2Deferral>? GetDeferral(this ICoreWebView2NotificationReceivedEventArgs instance)
    {
        ArgumentNullException.ThrowIfNull(instance);

        IComObject<ICoreWebView2Deferral>? deferral;
        instance.GetDeferral(out var deferralNative).ThrowOnError();
        deferral = deferralNative != null ? new ComObject<ICoreWebView2Deferral>(deferralNative) : null;
        return deferral;
    }

    public static IComObject<ICoreWebView2Deferral>? GetDeferral(this IComObject<ICoreWebView2NotificationReceivedEventArgs> instance) => GetDeferral(instance?.Object!);

    extension(ICoreWebView2NotificationReceivedEventArgs instance)
    {
        public string? SenderOrigin
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_SenderOrigin(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public IComObject<ICoreWebView2Notification>? Notification
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Notification(out var value).ThrowOnError();
                return value != null ? new ComObject<ICoreWebView2Notification>(value) : null;
            }
        }

        public bool Handled
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Handled(out var value).ThrowOnError();
                return value;
            }

            set
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.put_Handled(value).ThrowOnError();
            }
        }
    }

    extension(IComObject<ICoreWebView2NotificationReceivedEventArgs> instance)
    {
        public string? SenderOrigin
        {
            get => (instance?.Object!).SenderOrigin;
        }

        public IComObject<ICoreWebView2Notification>? Notification
        {
            get => (instance?.Object!).Notification;
        }

        public bool Handled
        {
            get => (instance?.Object!).Handled;
            set => (instance?.Object!).Handled = value;
        }
    }
}
