namespace WebView2.Utilities;

[GeneratedComClass]
public partial class CoreWebView2DiagnosticReceivedEventHandler(Action<ICoreWebView2DiagnosticMonitor, ICoreWebView2DiagnosticReceivedEventArgs> handler)
    : ICoreWebView2DiagnosticReceivedEventHandler
{
    public virtual HRESULT Invoke(ICoreWebView2DiagnosticMonitor sender, ICoreWebView2DiagnosticReceivedEventArgs args)
    {
        try
        {
            handler(sender, args);
        }
        finally
        {
            DirectN.Extensions.Com.ComObject.FinalRelease((object)sender as System.Runtime.InteropServices.Marshalling.ComObject);
        }

        return 0;
    }
}
