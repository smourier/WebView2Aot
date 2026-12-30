#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("5b495469-e119-438a-9b18-7604f25f2e49")]
public partial interface ICoreWebView2NavigationStartingEventArgs
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Uri(out PWSTR uri);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_IsUserInitiated(out BOOL isUserInitiated);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_IsRedirected(out BOOL isRedirected);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_RequestHeaders([MarshalUsing(typeof(UniqueComInterfaceMarshaller<ICoreWebView2HttpRequestHeaders>))] out ICoreWebView2HttpRequestHeaders requestHeaders);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Cancel(out BOOL cancel);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT put_Cancel(BOOL cancel);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_NavigationId(out ulong navigationId);
}
