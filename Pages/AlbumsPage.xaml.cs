using System.Windows;
using System.Windows.Controls;

namespace MusicLibraryApp.Pages
{
    public partial class AlbumsPage : Page
    {
        public AlbumsPage()
        {
            InitializeComponent();
        }

        private void AlbumsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AlbumsList.SelectedItem is ListBoxItem selected)
                SelectedAlbumText.Text = $"Информация об альбоме: {selected.Content}";
        }
        
        private void AlbumsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AlbumsList.SelectedItem is ListBoxItem item)
                MessageBox.Show($"Открыт альбом: {item.Content}", "Альбом", MessageBoxButton.OK);
        }

        private void AlbumsList_MouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        {
            SelectedAlbumText.Text = e.Delta > 0
                ? "Вы прокрутили вверх 🎵"
                : "Вы прокрутили вниз 🎶";
        }
        
        private void AlbumsList_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed && AlbumsList.SelectedItem != null)
            {
                DragDrop.DoDragDrop(AlbumsList, AlbumsList.SelectedItem, DragDropEffects.Copy);
            }
        }

        private void DropZone_DragEnter(object sender, DragEventArgs e)
        {
            DropZone.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.LavenderBlush);
        }

        private void DropZone_DragLeave(object sender, DragEventArgs e)
        {
            DropZone.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 249, 255));
        }

        private void DropZone_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(ListBoxItem)) is ListBoxItem dropped)
            {
                MessageBox.Show($"Вы начали воспроизведение альбома: {dropped.Content}", "Воспроизведение");
                DropZone.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 249, 255));
            }
        }


    }
}