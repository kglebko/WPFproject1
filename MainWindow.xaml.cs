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
        
        private void GoAlbums_Click(object sender, RoutedEventArgs e)  => MainFrame.Navigate(new Pages.AlbumsPage());
        
        private void GoInfo_Click(object sender, RoutedEventArgs e)  => MainFrame.Navigate(new Pages.HelpPage());
        
        private void GoSettings_Click(object sender, RoutedEventArgs e)  => MainFrame.Navigate(new Pages.SettingsPage());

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
        
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Key == System.Windows.Input.Key.F11)
                Fullscreen_Click(this, null);

            if (e.Key == System.Windows.Input.Key.Escape)
            {
                WindowStyle = WindowStyle.SingleBorderWindow;
                WindowState = WindowState.Normal;
            }
        }

    }
}
