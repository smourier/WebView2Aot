#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("e6fd529f-71fc-5743-88f5-56e67db1a9a2")]
public partial interface ICoreWebView2DiagnosticMonitor
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT add_DiagnosticReceived([MarshalUsing(typeof(UniqueComInterfaceMarshaller<ICoreWebView2DiagnosticReceivedEventHandler>))] ICoreWebView2DiagnosticReceivedEventHandler eventHandler, ref EventRegistrationToken token);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT remove_DiagnosticReceived(EventRegistrationToken token);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT SetDiagnosticFilter(COREWEBVIEW2_DIAGNOSTIC_CATEGORY category, PWSTR jsonFilter);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT RemoveDiagnosticFilter(COREWEBVIEW2_DIAGNOSTIC_CATEGORY category);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT Close();
}
