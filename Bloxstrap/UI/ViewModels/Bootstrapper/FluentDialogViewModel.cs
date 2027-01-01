using Bloxstrap.AppData;
using Bloxstrap.RobloxInterfaces;
using System;
using System.Threading.Channels;
using System.Windows.Media;
using Wpf.Ui.Appearance;

namespace Bloxstrap.UI.ViewModels.Bootstrapper
{
    public class FluentDialogViewModel : BootstrapperDialogViewModel
    {
        //TODO: FIX THE VERSION TEXT!
        public BackgroundType WindowBackdropType { get; set; } = BackgroundType.Mica;
        public SolidColorBrush MainWindowBackgroundBrush { get; set; } = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
        public string VersionText { get; } = string.Empty;
        public string ChannelText
        {
            get => _channelText;
            set
            {
                _channelText = value;
                OnPropertyChanged(nameof(ChannelText));
            }
        }
        private string _channelText = string.Empty;
        public FluentDialogViewModel(IBootstrapperDialog dialog, bool aero) : base(dialog)
        {
            WindowBackdropType = aero ? BackgroundType.Aero : BackgroundType.Mica;

            if (aero || App.Settings.Prop.UseAcrylicBackground)
            {
                var background = (Color)App.Current.Resources["ApplicationBackgroundColor"];
                background.A = aero ? (byte)128 : App.Settings.Prop.AcrylicBackgroundOpacity;
                MainWindowBackgroundBrush = new SolidColorBrush(background);
            }

            // First-run setup hasn't imported the user's channel or initialized the Roblox paths yet.
            if (!Paths.Initialized)
                return;

            string version = Utilities.GetRobloxVersionStr(dialog.Bootstrapper?.IsStudioLaunch ?? false);
            if (!string.IsNullOrEmpty(version))
                VersionText = $"{Strings.Common_Version}: {version}";

            ChannelText = $"{Strings.Common_Channel}: {Deployment.Channel}";

            Deployment.ChannelChanged += (_, newChannel) =>
            {
                ChannelText = $"{Strings.Common_Channel}: {newChannel}";
            };
        }
    }
}
