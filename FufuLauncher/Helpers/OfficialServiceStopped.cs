/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Messages;

namespace FufuLauncher.Helpers;

/// <summary>
/// 芙芙启动器官方服务器（fufu.skin / fu1.fun / cdn.fufu.skin / data.fufu.skin / cloud.fufu.skin /
/// certificate.fu1.fun / image.fu1.fun / developer-application.fufu.skin / status.fu1.fun 等）已停运。
/// 所有发往官方服务器的请求代码已注释停用，统一由此处给出“官方服务已停运”的提示文案。
/// </summary>
public static class OfficialServiceStopped
{
    public const string ZhMessage = "官方服务已停运";

    public const string EnMessage = "The official FufuLauncher service has been shut down.";

    private static bool IsChinese =>
        (ResourceExtensions.CurrentCulture ?? string.Empty)
        .StartsWith("zh", StringComparison.OrdinalIgnoreCase);

    public static string Message => IsChinese ? ZhMessage : EnMessage;

    public static InvalidOperationException CreateException() => new(Message);

    /// <summary>
    /// 判断 URL 是否指向已停运的芙芙官方域名（fufu.skin / fu1.fun 及其子域）。
    /// 用于拦截用户手动输入的官方下载地址，避免再向官方服务器发起请求。
    /// </summary>
    public static bool IsOfficialUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)) return false;
        var host = uri.Host;
        return host.Equals("fufu.skin", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".fufu.skin", StringComparison.OrdinalIgnoreCase)
            || host.Equals("fu1.fun", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".fu1.fun", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 在主窗口以 InfoBar 通知的形式提示“官方服务已停运”。
    /// </summary>
    public static void Notify(string? title = null)
    {
        try
        {
            WeakReferenceMessenger.Default.Send(new NotificationMessage(
                title ?? (IsChinese ? ZhMessage : "Service stopped"),
                Message,
                NotificationType.Warning,
                5000));
        }
        catch
        {
            // 通知发送失败不影响主流程
        }
    }
}