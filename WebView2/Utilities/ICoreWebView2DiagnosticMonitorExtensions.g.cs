#nullable enable
namespace WebView2.Utilities;

public static partial class ICoreWebView2DiagnosticMonitorExtensions
{
    public static HRESULT SetDiagnosticFilter(this ICoreWebView2DiagnosticMonitor instance, COREWEBVIEW2_DIAGNOSTIC_CATEGORY category, string? jsonFilter, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        using var jsonFilterStr = new DirectN.Extensions.Utilities.Pwstr(jsonFilter);
        return instance.SetDiagnosticFilter(category, jsonFilterStr).ThrowOnError(throwOnError);
    }

    public static HRESULT RemoveDiagnosticFilter(this ICoreWebView2DiagnosticMonitor instance, COREWEBVIEW2_DIAGNOSTIC_CATEGORY category, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.RemoveDiagnosticFilter(category).ThrowOnError(throwOnError);
    }

    public static HRESULT Close(this ICoreWebView2DiagnosticMonitor instance, bool throwOnError = true)
    {
        ArgumentNullException.ThrowIfNull(instance);

        return instance.Close().ThrowOnError(throwOnError);
    }

    public static HRESULT SetDiagnosticFilter(this IComObject<ICoreWebView2DiagnosticMonitor> instance, COREWEBVIEW2_DIAGNOSTIC_CATEGORY category, string? jsonFilter, bool throwOnError = true) => SetDiagnosticFilter(instance?.Object!, category, jsonFilter, throwOnError);

    public static HRESULT RemoveDiagnosticFilter(this IComObject<ICoreWebView2DiagnosticMonitor> instance, COREWEBVIEW2_DIAGNOSTIC_CATEGORY category, bool throwOnError = true) => RemoveDiagnosticFilter(instance?.Object!, category, throwOnError);

    public static HRESULT Close(this IComObject<ICoreWebView2DiagnosticMonitor> instance, bool throwOnError = true) => Close(instance?.Object!, throwOnError);
}
