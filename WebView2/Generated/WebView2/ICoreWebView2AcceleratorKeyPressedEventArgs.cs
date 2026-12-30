#nullable enable
namespace WebView2;

[GeneratedComInterface, Guid("9f760f8a-fb79-42be-9990-7b56900fa9c7")]
public partial interface ICoreWebView2AcceleratorKeyPressedEventArgs
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_KeyEventKind(out COREWEBVIEW2_KEY_EVENT_KIND keyEventKind);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_VirtualKey(out uint virtualKey);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_KeyEventLParam(out int lParam);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_PhysicalKeyStatus(out COREWEBVIEW2_PHYSICAL_KEY_STATUS physicalKeyStatus);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT get_Handled(out BOOL handled);
    
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    HRESULT put_Handled(BOOL handled);
}
