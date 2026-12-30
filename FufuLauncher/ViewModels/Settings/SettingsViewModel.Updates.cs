/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.Services.PluginMirror;

namespace FufuLauncher.ViewModels;

public partial class SettingsViewModel
{
    #region 更新与公告

    partial void OnIsUseThirdPartyCDNEnabledChanged(bool value)
    {
        if (_isInitializing) return;
        _ = _localSettingsService.SaveSettingAsync("IsUseThirdPartyCDNEnabled", value);
    }

    partial void OnIsPreviewUpdateAnnouncementEnabledChanged(bool value)
    {
        if (_isInitializing) return;
        _ = _localSettingsService.SaveSettingAsync("IsPreviewUpdateAnnouncementEnabled", value);
    }

    partial void OnIsPluginMirrorAccelerationEnabledChanged(bool value)
    {
        if (_isInitializing) return;
        _ = _localSettingsService.SaveSettingAsync(PluginMirrorDownloadService.SettingKey, value);
    }

    private void CheckUpdate()
    {
        LaunchUpdater();
    }

    private void CheckPreviewUpdate()
    {
        LaunchUpdater(isPreview: true);
    }

    private void CheckRollback()
    {
        LaunchUpdater(rollback: true);
    }

    private void LaunchUpdater(bool isPreview = false, bool rollback = false)
    {
        // [官方服务已停运] 自更新器依赖芙芙官方服务器（fufu.skin / fu1.fun / cdn.fufu.skin），已停运，
        // 不再启动 UpdateFufuLauncher.exe，直接给出“官方服务已停运”提示。原启动代码保留在下方（不可达）。
        OfficialServiceStopped.Notify();
        return;

        try
        {
            string updaterPath = Path.Combine(AppContext.BaseDirectory, "UpdateFufuLauncher.exe");

            if (File.Exists(updaterPath))
            {
                var arguments = $"--use-third-party-cdn={IsUseThirdPartyCDNEnabled.ToString().ToLower()}" +
                                $" --installed-version={AppVersionHelper.FullVersion}";
                if (ResourceExtensions.CurrentCulture?.StartsWith("vi", StringComparison.OrdinalIgnoreCase) == true)
                {
                    arguments += " --lang=vi-VN";
                }
                if (isPreview)
                {
                    arguments += " --preview";
                }

                if (rollback)
                {
                    arguments += " --rollback";
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = updaterPath,
                    UseShellExecute = true,
                    Verb = "runas",
                    Arguments = arguments
                };
                Process.Start(startInfo);
            }
            else
            {
                DebugLog.Info("SettingsViewModel.Updates", "UpdateFufuLauncher.exe not found");
            }
        }
        catch (Exception ex)
        {
            DebugLog.Info("SettingsViewModel.Updates", $"Failed to start updater: {ex.Message}");
        }
    }

    private static string GetVersionDescription()
    {
        return $"FufuLauncher - {AppVersionHelper.FullVersion}";
    }

    #endregion
}