namespace WebView2.Utilities;

public static partial class ICoreWebView2SharedBufferExtensions
{
    public static ulong GetSize(this ICoreWebView2SharedBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.get_Size(out var value).ThrowOnError();
        return value;
    }

    public static nint GetBuffer(this ICoreWebView2SharedBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.get_Buffer(out var value).ThrowOnError();
        return value;
    }

    public static IStream OpenStream(this ICoreWebView2SharedBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.OpenStream(out var value).ThrowOnError();
        return value;
    }

    public static HANDLE GetFileMappingHandle(this ICoreWebView2SharedBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.get_FileMappingHandle(out var value).ThrowOnError();
        return value;
    }

    public static void Close(this ICoreWebView2SharedBuffer buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.Close().ThrowOnError();
    }
}
