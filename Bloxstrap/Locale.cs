using System.Windows;

namespace Bloxstrap
{
    internal static class Locale
    {
        public static CultureInfo CurrentCulture { get; } = CultureInfo.GetCultureInfo("vi");

        public static void Initialize()
        {
            CultureInfo.DefaultThreadCurrentUICulture = CurrentCulture;
            Thread.CurrentThread.CurrentUICulture = CurrentCulture;
            Strings.Culture = CurrentCulture;

#if QA_BUILD
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler((sender, _) =>
            {
                var window = (Window)sender;
                window.BorderBrush = System.Windows.Media.Brushes.Red;
                window.BorderThickness = new Thickness(4);
            }));
#endif
        }
    }
}
