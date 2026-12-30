#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2PermissionSettingExtensions
{
    extension(ICoreWebView2PermissionSetting instance)
    {
        public COREWEBVIEW2_PERMISSION_KIND PermissionKind
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_PermissionKind(out var value).ThrowOnError();
                return value;
            }
        }

        public string? PermissionOrigin
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_PermissionOrigin(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public COREWEBVIEW2_PERMISSION_STATE PermissionState
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_PermissionState(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2PermissionSetting> instance)
    {
        public COREWEBVIEW2_PERMISSION_KIND PermissionKind
        {
            get => (instance?.Object!).PermissionKind;
        }

        public string? PermissionOrigin
        {
            get => (instance?.Object!).PermissionOrigin;
        }

        public COREWEBVIEW2_PERMISSION_STATE PermissionState
        {
            get => (instance?.Object!).PermissionState;
        }
    }
}
