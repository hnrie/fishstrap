using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Bloxstrap
{
    internal static class Locale
    {
        public static CultureInfo CurrentCulture { get; } = CultureInfo.GetCultureInfo("vi-VN");

        public static void Initialize()
        {
            CultureInfo.DefaultThreadCurrentUICulture = CurrentCulture;
            Thread.CurrentThread.CurrentUICulture = CurrentCulture;
            Strings.Culture = CurrentCulture;

            // WPF's default editing menu follows the installed Windows language pack.
            EventManager.RegisterClassHandler(typeof(TextBoxBase), FrameworkElement.LoadedEvent, new RoutedEventHandler((sender, _) =>
            {
                var field = (TextBoxBase)sender;
                if (field.ContextMenu != null || field.ReadLocalValue(FrameworkElement.ContextMenuProperty) != DependencyProperty.UnsetValue)
                    return;

                field.ContextMenu = new ContextMenu
                {
                    Items =
                    {
                        new MenuItem { Header = "Hoàn tác", CommandTarget = field, Command = ApplicationCommands.Undo },
                        new MenuItem { Header = "Làm lại", CommandTarget = field, Command = ApplicationCommands.Redo },
                        new Separator(),
                        new MenuItem { Header = "Cắt", CommandTarget = field, Command = ApplicationCommands.Cut },
                        new MenuItem { Header = "Sao chép", CommandTarget = field, Command = ApplicationCommands.Copy },
                        new MenuItem { Header = "Dán", CommandTarget = field, Command = ApplicationCommands.Paste },
                        new Separator(),
                        new MenuItem { Header = "Chọn tất cả", CommandTarget = field, Command = ApplicationCommands.SelectAll }
                    }
                };
            }));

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
