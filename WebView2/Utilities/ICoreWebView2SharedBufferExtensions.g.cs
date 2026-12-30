#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2SharedBufferExtensions
{
    extension(ICoreWebView2SharedBuffer instance)
    {
        public ulong Size
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Size(out var value).ThrowOnError();
                return value;
            }
        }

        public nint Buffer
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Buffer(out var value).ThrowOnError();
                return value;
            }
        }

        public HANDLE FileMappingHandle
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_FileMappingHandle(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2SharedBuffer> instance)
    {
        public ulong Size
        {
            get => (instance?.Object!).Size;
        }

        public nint Buffer
        {
            get => (instance?.Object!).Buffer;
        }

        public HANDLE FileMappingHandle
        {
            get => (instance?.Object!).FileMappingHandle;
        }
    }
}
