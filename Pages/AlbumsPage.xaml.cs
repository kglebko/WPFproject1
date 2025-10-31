using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MusicLibraryApp.Commands;

namespace MusicLibraryApp.Pages
{
    public partial class AlbumsPage : Page
    {
        public AlbumsPage()
        {
            InitializeComponent();
            AlbumPlayed += AlbumsPage_AlbumPlayed;
            
            CommandBindings.Add(new CommandBinding(CustomCommands.Play, Play_Executed, Play_CanExecute));
            CommandBindings.Add(new CommandBinding(CustomCommands.Pause, Pause_Executed, Pause_CanExecute));
            CommandBindings.Add(new CommandBinding(CustomCommands.Stop, Stop_Executed, Stop_CanExecute));
            CommandBindings.Add(new CommandBinding(CustomCommands.DeleteAlbum, DeleteAlbum_Executed, DeleteAlbum_CanExecute));
            
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Open, Open_Executed));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Save, Save_Executed));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, Copy_Executed));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, Paste_Executed));
            CommandBindings.Add(new CommandBinding(MediaCommands.Play, MediaPlay_Executed));
        }
        
        private void Log(string message)
        {
            LogText.Text += $"{DateTime.Now:T}  {message}\n";
        }
        
        private void ClearLog_Click(object sender, RoutedEventArgs e)
        {
            LogText.Text = "";
        }
        
        private void Play_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string albumName = "текущий альбом";
            if (AlbumsList.SelectedItem is ListBoxItem selected)
                albumName = selected.Content.ToString();
            
            MessageBox.Show($"▶ Начато воспроизведение альбома: {albumName}!");
            Log($"Команда Play выполнена для: {albumName}");
        }

        private void Play_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = AlbumsList.SelectedItem != null;
        }

        private void Pause_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("⏸ Воспроизведение приостановлено.");
            Log("Команда Pause выполнена");
        }

        private void Pause_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void Stop_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("⏹ Воспроизведение остановлено.");
            Log("Команда Stop выполнена");
        }

        private void Stop_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void DeleteAlbum_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (AlbumsList.SelectedItem is ListBoxItem selected)
            {
                string albumName = selected.Content.ToString();
                var result = MessageBox.Show($"Вы уверены, что хотите удалить альбом '{albumName}'?", 
                                           "Удаление альбома", 
                                           MessageBoxButton.YesNo, 
                                           MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    MessageBox.Show($"Альбом '{albumName}' удален!");
                    Log($"Команда DeleteAlbum выполнена для: {albumName}");
                }
            }
        }

        private void DeleteAlbum_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = AlbumsList.SelectedItem != null;
        }
        
        private void AlbumsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AlbumsList.SelectedItem is ListBoxItem selected)
                SelectedAlbumText.Text = $"Информация об альбоме: {selected.Content}";
            
            CommandManager.InvalidateRequerySuggested();
        }
        
        private void DirectCommandCall()
        {
            if (CustomCommands.Play.CanExecute(null, this))
                CustomCommands.Play.Execute(null, this);
        }
        
        private void AlbumsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AlbumsList.SelectedItem is ListBoxItem item)
            {
                MessageBox.Show($"Открыт альбом: {item.Content}", "Альбом", MessageBoxButton.OK);
                Log($"Двойной клик по альбому: {item.Content}");
            }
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

        
        public delegate void AlbumPlayedEventHandler(object sender, string albumName);

        public event AlbumPlayedEventHandler AlbumPlayed;
        
        private void DropZone_Drop(object sender, DragEventArgs e)
        {
            if (!(e.Data.GetData(typeof(ListBoxItem)) is ListBoxItem dropped)) return;
            MessageBox.Show($"Вы начали воспроизведение альбома: {dropped.Content}", "Воспроизведение");
            DropZone.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 249, 255));
            
            AlbumPlayed?.Invoke(this, dropped.Content.ToString());
        }

        private void StackPanel_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Log($"[Туннелинг ↓] Событие дошло до StackPanel: {e.Source}");
        }

        private void StackPanel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Log($"[Пузырьковое ↑] Событие поднялось до StackPanel: {e.Source}");
        }

        private static void AlbumsPage_AlbumPlayed(object sender, string albumName)
        {
            MessageBox.Show($"Пользовательское событие: Альбом '{albumName}' начал воспроизведение!");
        }
        
        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Открытие файла (пример библиотечной команды).");
        }

        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Сохранение файла (пример библиотечной команды).");
        }

        private void Copy_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Копирование текста (пример библиотечной команды).");
        }

        private void Paste_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Вставка текста (пример библиотечной команды).");
        }

        private void MediaPlay_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Воспроизведение трека (встроенная команда MediaCommands.Play).");
        }
    }
}