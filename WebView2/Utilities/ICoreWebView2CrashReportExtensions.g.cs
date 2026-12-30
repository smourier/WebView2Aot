#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2CrashReportExtensions
{
    extension(ICoreWebView2CrashReport instance)
    {
        public string? BucketId
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_BucketId(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public string? CrashReportId
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_CrashReportId(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public uint ExceptionCode
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ExceptionCode(out var value).ThrowOnError();
                return value;
            }
        }

        public ulong FaultOffset
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_FaultOffset(out var value).ThrowOnError();
                return value;
            }
        }

        public string? FaultingModuleName
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_FaultingModuleName(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public string? FaultingModuleVersion
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_FaultingModuleVersion(out var value).ThrowOnError();
                return value.ToStringAndDispose();
            }
        }

        public ulong ReportTime
        {
            get
            {
                ArgumentNullException.ThrowIfNull(instance);

                instance.get_ReportTime(out var value).ThrowOnError();
                return value;
            }
        }
    }

    extension(IComObject<ICoreWebView2CrashReport> instance)
    {
        public string? BucketId
        {
            get => (instance?.Object!).BucketId;
        }

        public string? CrashReportId
        {
            get => (instance?.Object!).CrashReportId;
        }

        public uint ExceptionCode
        {
            get => (instance?.Object!).ExceptionCode;
        }

        public ulong FaultOffset
        {
            get => (instance?.Object!).FaultOffset;
        }

        public string? FaultingModuleName
        {
            get => (instance?.Object!).FaultingModuleName;
        }

        public string? FaultingModuleVersion
        {
            get => (instance?.Object!).FaultingModuleVersion;
        }

        public ulong ReportTime
        {
            get => (instance?.Object!).ReportTime;
        }
    }
}
