#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("76894681-4815-5862-bc52-6cca274c7fd9")]
public partial interface ICoreWebView2Environment16 : ICoreWebView2Environment15
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT CreateDiagnosticMonitor([MarshalUsing(typeof(UniqueComInterfaceMarshaller<ICoreWebView2DiagnosticMonitor>))] out ICoreWebView2DiagnosticMonitor value);
}
