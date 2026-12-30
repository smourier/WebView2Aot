#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2WindowFeaturesExtensions
{
    extension(ICoreWebView2WindowFeatures instance)
    {
        public bool HasPosition
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_HasPosition(out var value).ThrowOnError();
                return value;
            }
        }

        public bool HasSize
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_HasSize(out var value).ThrowOnError();
                return value;
            }
        }

        public uint Left
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Left(out var value).ThrowOnError();
                return value;
            }
        }

        public uint Top
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Top(out var value).ThrowOnError();
                return value;
            }
        }

        public uint Height
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Height(out var value).ThrowOnError();
                return value;
            }
        }

        public uint Width
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_Width(out var value).ThrowOnError();
                return value;
            }
        }

        public bool ShouldDisplayMenuBar
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ShouldDisplayMenuBar(out var value).ThrowOnError();
                return value;
            }
        }

        public bool ShouldDisplayStatus
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ShouldDisplayStatus(out var value).ThrowOnError();
                return value;
            }
        }

        public bool ShouldDisplayToolbar
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ShouldDisplayToolbar(out var value).ThrowOnError();
                return value;
            }
        }

        public bool ShouldDisplayScrollBars
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ShouldDisplayScrollBars(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2WindowFeatures> instance)
    {
        public bool HasPosition
        {
            get => (instance?.Object!).HasPosition;
        }

        public bool HasSize
        {
            get => (instance?.Object!).HasSize;
        }

        public uint Left
        {
            get => (instance?.Object!).Left;
        }

        public uint Top
        {
            get => (instance?.Object!).Top;
        }

        public uint Height
        {
            get => (instance?.Object!).Height;
        }

        public uint Width
        {
            get => (instance?.Object!).Width;
        }

        public bool ShouldDisplayMenuBar
        {
            get => (instance?.Object!).ShouldDisplayMenuBar;
        }

        public bool ShouldDisplayStatus
        {
            get => (instance?.Object!).ShouldDisplayStatus;
        }

        public bool ShouldDisplayToolbar
        {
            get => (instance?.Object!).ShouldDisplayToolbar;
        }

        public bool ShouldDisplayScrollBars
        {
            get => (instance?.Object!).ShouldDisplayScrollBars;
        }
    }
}
