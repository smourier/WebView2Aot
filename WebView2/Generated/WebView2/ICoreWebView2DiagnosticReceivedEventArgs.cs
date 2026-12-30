#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("54a956d5-ae14-5bd9-9994-e1e43f167ca1")]
public partial interface ICoreWebView2DiagnosticReceivedEventArgs
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Category(out COREWEBVIEW2_DIAGNOSTIC_CATEGORY value);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_DetailsAsJson(out PWSTR value);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Scope(out COREWEBVIEW2_DIAGNOSTIC_SCOPE value);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Timestamp(out long value);
}
