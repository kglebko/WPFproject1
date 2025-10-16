using System.Windows;

namespace MusicLibraryApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.HomePage());
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
        private void GoHome_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Pages.HomePage());
        private void GoArtists_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Pages.ArtistsPage());

        private void Fullscreen_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState != WindowState.Maximized || WindowStyle != WindowStyle.None)
            {
                WindowStyle = WindowStyle.None;
                WindowState = WindowState.Maximized;
            }
            else
            {
                WindowStyle = WindowStyle.SingleBorderWindow;
                WindowState = WindowState.Normal;
            }
        }
    }
}
