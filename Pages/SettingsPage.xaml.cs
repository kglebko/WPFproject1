using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MusicLibraryApp.Pages
{
    public partial class SettingsPage : Page
    {
    public SettingsPage()
    {
    InitializeComponent();
    }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = (ThemeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selected == "Тёмная")
            {
                Application.Current.Resources["PageBackgroundBrush"] = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                Application.Current.Resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(187, 134, 252));
                Application.Current.Resources["TextBrush"] = new SolidColorBrush(Colors.White);
            }
            else // Светлая
            {
                Application.Current.Resources["PageBackgroundBrush"] = new LinearGradientBrush(
                    Color.FromRgb(253, 246, 255),
                    Color.FromRgb(255, 240, 255),
                    new Point(0, 0),
                    new Point(0, 1)
                );
                Application.Current.Resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(221, 118, 253));
                Application.Current.Resources["TextBrush"] = new SolidColorBrush(Colors.Black);
            }

            UpdateGradientBrush();
        }

        private void AccentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = (AccentComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            switch (selected)
            {
                case "Фиолетовый":
                    Application.Current.Resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(221, 118, 253));
                    Application.Current.Resources["SecondaryBrush"] = new SolidColorBrush(Color.FromRgb(170, 90, 230));
                    break;
                case "Розовый":
                    Application.Current.Resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(255, 105, 180));
                    Application.Current.Resources["SecondaryBrush"] = new SolidColorBrush(Color.FromRgb(255, 182, 193));
                    break;
                case "Оранжевый":
                    Application.Current.Resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(255, 165, 0));
                    Application.Current.Resources["SecondaryBrush"] = new SolidColorBrush(Color.FromRgb(255, 200, 100));
                    break;
            }

            UpdateGradientBrush();
        }

        private void UpdateGradientBrush()
        {
            if (Application.Current.Resources["AccentBrush"] is SolidColorBrush accent &&
                Application.Current.Resources["SecondaryBrush"] is SolidColorBrush secondary)
            {
                Application.Current.Resources["GradientBrush"] = new LinearGradientBrush(
                    accent.Color, secondary.Color, new Point(0, 0), new Point(1, 1));
            }
        }
    }

}