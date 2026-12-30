#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("4088716f-83b5-57b2-a935-477929391c8e")]
public partial interface ICoreWebView2DiagnosticReceivedEventHandler
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT Invoke([MarshalUsing(typeof(UniqueComInterfaceMarshaller<ICoreWebView2DiagnosticMonitor>))] ICoreWebView2DiagnosticMonitor sender, [MarshalUsing(typeof(UniqueComInterfaceMarshaller<ICoreWebView2DiagnosticReceivedEventArgs>))] ICoreWebView2DiagnosticReceivedEventArgs args);
}
