/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using System.Text;
using System.Diagnostics;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace FufuLauncher.ViewModels
{
    public partial class AgreementViewModel : ObservableObject
    {
        private readonly ILocalSettingsService _localSettingsService;
        private CancellationTokenSource? _agreementTranslationCts;
        public AgreementDocument Agreement { get; } = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isIconCheckMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isDataDirMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isTrustMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isCompleteMode;

        [ObservableProperty] private string _dataPath = Helpers.AppPaths.DataDir;

        [ObservableProperty] private string _cachePath = Helpers.AppPaths.CacheDir;

        [ObservableProperty] private bool _isTelemetryEnabled;

        public Visibility AgreementVisibility =>
            (!IsIconCheckMode && !IsDataDirMode && !IsTrustMode && !IsCompleteMode)
                ? Visibility.Visible
                : Visibility.Collapsed;

        public Visibility IconCheckVisibility =>
            (IsIconCheckMode && !IsDataDirMode && !IsTrustMode && !IsCompleteMode)
                ? Visibility.Visible
                : Visibility.Collapsed;

        public Visibility DataDirVisibility =>
            (IsDataDirMode && !IsTrustMode && !IsCompleteMode) ? Visibility.Visible : Visibility.Collapsed;

        public Visibility TrustVisibility =>
            (IsTrustMode && !IsCompleteMode) ? Visibility.Visible : Visibility.Collapsed;

        public Visibility CompleteVisibility => IsCompleteMode ? Visibility.Visible : Visibility.Collapsed;

        public Visibility HintVisibility =>
            (Agreement.HasRead || HasAgreementLoadFailed || IsAgreementLoading)
                ? Visibility.Collapsed
                : Visibility.Visible;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(LoadingVisibility))]
        [NotifyPropertyChangedFor(nameof(HintVisibility))]
        private bool _isAgreementLoading;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementErrorVisibility))]
        [NotifyPropertyChangedFor(nameof(HintVisibility))]
        [NotifyPropertyChangedFor(nameof(SkipHintVisibility))]
        [NotifyPropertyChangedFor(nameof(CanAcceptAgreement))]
        private bool _hasAgreementLoadFailed;

        public Visibility LoadingVisibility => IsAgreementLoading ? Visibility.Visible : Visibility.Collapsed;

        public Visibility AgreementErrorVisibility =>
            HasAgreementLoadFailed ? Visibility.Visible : Visibility.Collapsed;

        public Visibility SkipHintVisibility =>
            HasAgreementLoadFailed ? Visibility.Visible : Visibility.Collapsed;

        public bool CanAcceptAgreement => Agreement.HasRead || HasAgreementLoadFailed;

        private static bool IsSimplifiedChinese
        {
            get
            {
                var culture = ResourceExtensions.CurrentCulture;
                if (string.IsNullOrWhiteSpace(culture))
                {
                    culture = Windows.System.UserProfile.GlobalizationPreferences.Languages.FirstOrDefault();
                }

                return culture != null && culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
            }
        }

        public async Task InitializeAgreementTextAsync()
        {
            if (IsAgreementLoading || Agreement.Text.Length > 0) return;

            Agreement.IsChecked = false;
            IsAgreementLoading = true;
            HasAgreementLoadFailed = false;

            try
            {
                var url = IsSimplifiedChinese ? ApiEndpoints.CnUserAgreementUrl : ApiEndpoints.EnUserAgreementUrl;
                var remoteText = await FetchAgreementTextAsync(url);

                if (IsUsableAgreement(remoteText))
                {
                    Agreement.ShowOriginal(remoteText);

                    var culture = ResourceExtensions.CurrentCulture;
                    if (LanguagePreferenceResolver.IsVietnamese(culture) &&
                        TranslationService.TryGetTargetLanguage(culture, out var targetLang))
                    {
                        _ = TranslateAgreementInBackgroundAsync(remoteText, targetLang);
                    }
                }
                else
                {
                    HasAgreementLoadFailed = true;
                }
            }
            catch (Exception ex)
            {
                DebugLog.Info("AgreementViewModel", $"[Agreement] Remote agreement fetch failed: {ex.Message}");
                HasAgreementLoadFailed = true;
            }
            finally
            {
                IsAgreementLoading = false;
            }
        }

        private async Task TranslateAgreementInBackgroundAsync(string remoteText, string targetLang)
        {
            _agreementTranslationCts?.Cancel();
            using var translationCts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            _agreementTranslationCts = translationCts;

            try
            {
                var (translated, allSucceeded) = await TranslationService.Instance.TryTranslateParagraphAsync(
                    remoteText, $"en|{targetLang}", translationCts.Token);
                if (!translationCts.IsCancellationRequested && allSucceeded)
                {
                    Agreement.TryShowTranslation(remoteText, translated);
                }
            }
            catch
            {
                // Keep already-displayed remoteText on cancellation or translation failure.
            }
            finally
            {
                if (ReferenceEquals(_agreementTranslationCts, translationCts))
                {
                    _agreementTranslationCts = null;
                }
            }
        }

        private static bool IsUsableAgreement(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length < 80) return false;

            var head = text[..Math.Min(200, text.Length)];
            return !head.Contains("<html", StringComparison.OrdinalIgnoreCase) &&
                   !head.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase);
        }

        private const string LocalAgreementNoticeZh = """
            芙芙启动器用户协议说明（本地版）

            芙芙启动器官方服务器（fufu.skin / fu1.fun 等）已停运，原《用户协议》原文托管在官方服务器上，现已无法获取。
            本启动器为基于官方最终版源码（1.7.3.1，MIT 许可）制作的离线修改版，已停用所有连接芙芙官方服务器的网络请求，仅保留游戏官方（米哈游 / 米游社）及第三方公开接口的相关功能。

            使用本软件即表示您已知悉：
            1. 本软件按“现状”提供，不对可用性、稳定性作任何明示或默示担保；
            2. 您应自行遵守所在地区的法律法规及游戏服务条款，因使用本软件产生的任何后果由使用者自行承担；
            3. 本软件不再包含官方服务器下发的在线授权、公告、插件商店或更新内容。

            勾选“我已阅读并同意”并继续即表示您接受以上说明。
            """;

        private const string LocalAgreementNoticeEn = """
            FufuLauncher User Agreement Notice (Local Edition)

            The official FufuLauncher servers (fufu.skin / fu1.fun and related domains) have been shut down, and the original User Agreement hosted on them can no longer be fetched.
            This launcher is an offline-modified build based on the official final source (1.7.3.1, MIT License). All network requests to FufuLauncher official servers have been disabled; only official game services (miHoYo / HoYoLAB) and third-party public APIs are kept.

            By using this software you acknowledge that:
            1. The software is provided "AS IS", without warranty of any kind, express or implied;
            2. You are responsible for complying with your local laws and the game's terms of service, and you bear any consequences of using this software;
            3. Online authorization, announcements, plugin store and updates from the official servers are no longer available.

            Checking "I have read and agree" and continuing means you accept the above notice.
            """;

        private static async Task<string> FetchAgreementTextAsync(string url)
        {
            // [官方服务已停运] 用户协议原文（fufu.skin / fu1.fun 的 CN-UserAgreement.txt、EN-UserAgreement.txt）已停运，
            // 跳过请求，改用内置的本地说明文本，保证首次启动仍能完成确认流程。原请求代码保留在下方注释中。
            await Task.CompletedTask.ConfigureAwait(false);
            return url.Contains("CN-", StringComparison.OrdinalIgnoreCase)
                ? LocalAgreementNoticeZh
                : LocalAgreementNoticeEn;

            /* [官方服务已停运] 原请求代码已注释：
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.All
            };

            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var bytes = await client.GetByteArrayAsync(url);
            var text = Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF');
            return text.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
            */
        }

        public IAsyncRelayCommand TroubleshootIconsCommand
        {
            get;
        }

        public IAsyncRelayCommand BrowseDataPathCommand
        {
            get;
        }

        public IAsyncRelayCommand BrowseCachePathCommand
        {
            get;
        }

        [ObservableProperty] [NotifyPropertyChangedFor(nameof(PathErrorVisibility))]
        private string _pathError = string.Empty;

        public Visibility PathErrorVisibility =>
            string.IsNullOrEmpty(PathError) ? Visibility.Collapsed : Visibility.Visible;

        public AgreementViewModel(ILocalSettingsService localSettingsService)
        {
            _localSettingsService = localSettingsService;
            Agreement.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName != nameof(AgreementDocument.HasRead)) return;
                OnPropertyChanged(nameof(HintVisibility));
                OnPropertyChanged(nameof(CanAcceptAgreement));
            };

            TroubleshootIconsCommand = new AsyncRelayCommand(OnIconsMissingAsync);
            BrowseDataPathCommand = new AsyncRelayCommand(PickDataPathAsync);
            BrowseCachePathCommand = new AsyncRelayCommand(PickCachePathAsync);
        }

        public void EnterIconCheckStep()
        {
            IsIconCheckMode = true;
        }

        public void EnterDataDirStep()
        {
            IsDataDirMode = true;
        }

        public async Task InitTelemetryChoiceAsync()
        {
            IsTelemetryEnabled = await TelemetryOptIn.ResolveEnabledAsync(_localSettingsService);
        }

        public async Task<bool> TryPrepareDataDirStepAsync()
        {
            try
            {
                var validationError = Helpers.AppPaths.ValidateCustomPaths(DataPath, CachePath);
                if (validationError != null)
                {
                    PathError = validationError;
                    return false;
                }

                Helpers.AppPaths.SaveCustomPaths(DataPath, CachePath);
                Helpers.AppPaths.FinalizeFirstRun();

                await TelemetryOptIn.SaveUserChoiceAsync(_localSettingsService, IsTelemetryEnabled);

                PathError = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
                DebugLog.Info("AgreementViewModel", $"[Agreement] TryPrepareDataDirStep failed: {ex}");
                return false;
            }
        }

        public void EnterTrustStep()
        {
            IsTrustMode = true;
        }

        public void EnterCompleteStep()
        {
            IsCompleteMode = true;
        }

        public async Task<bool> SaveAgreementAcceptedAsync()
        {
            try
            {
                if (await _localSettingsService.TrySaveSettingAsync("UserAgreementAccepted", true))
                {
                    return true;
                }

                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), "UserAgreementAccepted");
                return false;
            }
            catch (Exception ex)
            {
                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
                DebugLog.Info("AgreementViewModel", $"[Agreement] SaveAgreementAcceptedAsync failed: {ex}");
                return false;
            }
        }

        public bool TryRestart()
        {
            if (AppRestartHelper.TryRestart())
            {
                return true;
            }

            DebugLog.Info("AgreementViewModel", "[Agreement] Manual restart failed");
            return false;
        }

        private async Task OnIconsMissingAsync()
        {
            var helpUrl = ApiEndpoints.IconTroubleshootUrl;

            if (!string.IsNullOrEmpty(helpUrl) && Uri.TryCreate(helpUrl, UriKind.Absolute, out var uri))
            {
                await Windows.System.Launcher.LaunchUriAsync(uri);
            }
        }

        private async Task PickDataPathAsync()
        {
            var folder = await PickFolderAsync();
            if (folder != null)
            {
                PathError = string.Empty;
                DataPath = folder;
            }
        }

        private async Task PickCachePathAsync()
        {
            var folder = await PickFolderAsync();
            if (folder != null)
            {
                PathError = string.Empty;
                CachePath = folder;
            }
        }

        private static async Task<string?> PickFolderAsync()
            => await FilePickerService.PickFolderAsync(null, PickerLocationId.ComputerFolder);
    }
}