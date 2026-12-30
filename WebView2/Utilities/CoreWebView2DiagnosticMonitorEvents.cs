namespace WebView2.Utilities;

public sealed class CoreWebView2DiagnosticMonitorEvents(ICoreWebView2DiagnosticMonitor instance) : IDisposable
{
    private readonly ICoreWebView2DiagnosticMonitor _instance = instance ?? throw new ArgumentNullException(nameof(instance));
    private EventHandler<ICoreWebView2DiagnosticReceivedEventArgs>? _diagnosticReceived;
    private EventRegistrationToken _diagnosticReceivedToken;

    public CoreWebView2DiagnosticMonitorEvents(IComObject<ICoreWebView2DiagnosticMonitor> instance)
        : this(instance?.Object!)
    {
    }

    public ICoreWebView2DiagnosticMonitor Instance => _instance;

    public event EventHandler<ICoreWebView2DiagnosticReceivedEventArgs>? DiagnosticReceived
    {
        add
        {
            if (_diagnosticReceived == null)
            {
                _instance.add_DiagnosticReceived(new CoreWebView2DiagnosticReceivedEventHandler((sender, args) => _diagnosticReceived?.Invoke(sender, args)), ref _diagnosticReceivedToken).ThrowOnError();
            }

            _diagnosticReceived += value;
        }
        remove
        {
            _diagnosticReceived -= value;
            if (_diagnosticReceived == null)
            {
                _instance.remove_DiagnosticReceived(_diagnosticReceivedToken);
            }
        }
    }

    public void Dispose()
    {
        if (_diagnosticReceived != null)
        {
            _diagnosticReceived = null;
            _instance.remove_DiagnosticReceived(_diagnosticReceivedToken);
        }
    }
}
