using System.Windows;

using Bloxstrap.UI.Elements.Bootstrapper;
using Bloxstrap.UI.Elements.Dialogs;

namespace Bloxstrap.UI
{
    static class Frontend
    {
        // System and server error messages can be in any language. Keep them in the log.
        public static string DescribeError(Exception error)
        {
            return error switch
            {
                CustomThemeException => error.Message,
                ChecksumFailedException => "Tệp tải về không khớp với bản gốc. Hãy tải lại.",
                UnauthorizedAccessException => "Fishstrap không có quyền truy cập. Hãy kiểm tra quyền của bạn đối với tệp hoặc thư mục này.",
                FileNotFoundException or DirectoryNotFoundException => "Không tìm thấy tệp hoặc thư mục. Hãy kiểm tra lại đường dẫn.",
                PathTooLongException => "Đường dẫn quá dài. Hãy chọn thư mục có đường dẫn ngắn hơn.",
                IOException => "Không thể đọc hoặc ghi tệp. Hãy đóng ứng dụng đang dùng tệp và kiểm tra dung lượng trống trên ổ đĩa.",
                JsonException json when json.LineNumber is long line => $"Hãy kiểm tra lại cách viết JSON ở dòng {line + 1}.",
                System.Xml.XmlException xml => $"Hãy kiểm tra tệp XML ở dòng {xml.LineNumber}, cột {xml.LinePosition}.",
                JsonException or InvalidDataException or FormatException => "Dữ liệu không đúng định dạng. Hãy kiểm tra lại nội dung.",
                TimeoutException or TaskCanceledException => Strings.Dialog_Connectivity_TimedOut,
                InvalidChannelException { StatusCode: { } status } => string.Format(Strings.Channel_HttpError, (int)status),
                HttpResponseException response => string.Format(Strings.Channel_HttpError, (int)response.ResponseMessage.StatusCode),
                HttpRequestException { StatusCode: { } code } => string.Format(Strings.Channel_HttpError, (int)code),
                HttpRequestException or System.Net.Sockets.SocketException => "Hãy kiểm tra kết nối mạng rồi thử lại.",
                InvalidHTTPResponseException => "Máy chủ gửi về dữ liệu không hợp lệ. Hãy thử lại sau.",
                { InnerException: { } inner } => DescribeError(inner),
                _ => "Hãy thử lại. Nếu lỗi vẫn xảy ra, hãy gửi nhật ký Fishstrap cho người hỗ trợ."
            };
        }

        public static MessageBoxResult ShowMessageBox(string message, MessageBoxImage icon = MessageBoxImage.None, MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxResult defaultResult = MessageBoxResult.None)
        {
            App.Logger.WriteLine("Frontend::ShowMessageBox", message);

            if (App.LaunchSettings.QuietFlag.Active)
                return defaultResult;

            return ShowFluentMessageBox(message, icon, buttons);
        }

        public static void ShowPlayerErrorDialog(bool crash = false)
        {
            if (App.LaunchSettings.QuietFlag.Active)
                return;

            string topLine = Strings.Dialog_PlayerError_FailedLaunch;

            if (crash)
                topLine = Strings.Dialog_PlayerError_Crash;

            string info = String.Format(
                Strings.Dialog_PlayerError_HelpInformation,
                $"https://github.com/{App.ProjectRepository}/wiki/Roblox-crashes-or-does-not-launch",
                $"https://github.com/{App.ProjectRepository}/wiki/Switching-between-Roblox-and-Bloxstrap"
            );

            ShowMessageBox($"{topLine}\n\n{info}", MessageBoxImage.Error);
        }

        public static void ShowExceptionDialog(Exception exception)
        {
            if (App.LaunchSettings.QuietFlag.Active)
                return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                new ExceptionDialog(exception).ShowDialog();
            });
        }

        public static void ShowConnectivityDialog(string title, string description, MessageBoxImage image, Exception exception)
        {
            if (App.LaunchSettings.QuietFlag.Active)
                return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                new ConnectivityDialog(title, description, image, exception).ShowDialog();
            });
        }

        private static IBootstrapperDialog GetCustomBootstrapper()
        {
            const string LOG_IDENT = "Frontend::GetCustomBootstrapper";

            Directory.CreateDirectory(Paths.CustomThemes);

            try
            {
                if (App.Settings.Prop.SelectedCustomTheme == null)
                    throw new CustomThemeException(Strings.CustomTheme_Errors_NoThemeSelected);

                CustomDialog dialog = new CustomDialog();
                dialog.ApplyCustomTheme(App.Settings.Prop.SelectedCustomTheme);
                return dialog;
            }
            catch (Exception ex)
            {
                App.Logger.WriteException(LOG_IDENT, ex);

                if (!App.LaunchSettings.QuietFlag.Active)
                    Frontend.ShowMessageBox(string.Format(Strings.CustomTheme_SetupFailed, DescribeError(ex)), MessageBoxImage.Error);

                return GetBootstrapperDialog(BootstrapperStyle.FluentDialog);
            }
        }

        public static IBootstrapperDialog GetBootstrapperDialog(BootstrapperStyle style)
        {
            return style switch
            {
                BootstrapperStyle.VistaDialog => new VistaDialog(),
                BootstrapperStyle.LegacyDialog2008 => new LegacyDialog2008(),
                BootstrapperStyle.LegacyDialog2011 => new LegacyDialog2011(),
                BootstrapperStyle.ProgressDialog => new ProgressDialog(),
                BootstrapperStyle.ClassicFluentDialog => new ClassicFluentDialog(),
                BootstrapperStyle.TerminalDialog => new TerminalDialog(),   
                BootstrapperStyle.TwentyFiveDialog => new TwentyFiveDialog(),
                BootstrapperStyle.ByfronDialog => new ByfronDialog(),
                BootstrapperStyle.FluentDialog => new FluentDialog(false),
                BootstrapperStyle.FluentAeroDialog => new FluentDialog(true),
                BootstrapperStyle.CustomDialog => GetCustomBootstrapper(),
                _ => new FluentDialog(false)
            };
        }

        private static MessageBoxResult ShowFluentMessageBox(string message, MessageBoxImage icon, MessageBoxButton buttons)
        {
            return Application.Current.Dispatcher.Invoke(new Func<MessageBoxResult>(() =>
            {
                var messagebox = new FluentMessageBox(message, icon, buttons);
                messagebox.ShowDialog();
                return messagebox.Result;
            }));
        }

        public static void ShowBalloonTip(string title, string message, System.Windows.Forms.ToolTipIcon icon = System.Windows.Forms.ToolTipIcon.None, int timeout = 5)
        {
            var notifyIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = Properties.Resources.IconBloxstrap,
                Text = App.ProjectName,
                Visible = true
            };

            notifyIcon.ShowBalloonTip(timeout, title, message, icon);
        }
    }
}
