using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher.Views;

public sealed partial class SettingsPage
{
    private async void OnOfficialWebsiteLinkClick(object sender, RoutedEventArgs e)
    {
        // [官方服务已停运] 官网（fu1.fun）已停运，点击不再打开网页，直接提示停运。
        await ShowSafeDialogAsync(new ContentDialog
        {
            Title = "AboutPage_OfficialWebsite".GetLocalized(),
            Content = OfficialServiceStopped.Message,
            CloseButtonText = "GotItBtn".GetLocalized(),
            XamlRoot = XamlRoot
        });
    }

    private async void OnOpenUpdateAnnouncementClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        button.IsEnabled = false;
        try
        {
            var updateInfoUrl = await App.GetService<IUpdateService>().GetUpdateAnnouncementUrlAsync();
            if (string.IsNullOrWhiteSpace(updateInfoUrl))
            {
                // [官方服务已停运] 更新公告由官方服务器（fufu.skin）提供，已停运，直接提示停运。
                await ShowSafeDialogAsync(new ContentDialog
                {
                    Title = "UpdateNotification_Title".GetLocalized(),
                    Content = OfficialServiceStopped.Message,
                    CloseButtonText = "GotItBtn".GetLocalized(),
                    XamlRoot = XamlRoot
                });
                return;
            }

            var isPreview = AppVersionHelper.IsPreviewBuild;
            var updateWindow = new UpdateNotificationWindow(updateInfoUrl, isPreview, showUpdateButton: false);
            updateWindow.Activate();
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}