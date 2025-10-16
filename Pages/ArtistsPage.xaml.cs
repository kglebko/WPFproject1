using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Input;

namespace MusicLibraryApp.Pages
{
    public partial class ArtistsPage : Page
    {

        private double left = 50;  
        private double top = 50; 

        public ArtistsPage()
        {
            InitializeComponent();
            LoadArtists();
            DraggableThumb.Margin = new Thickness(left, top, 0, 0);

            DraggableThumb.DragDelta += DraggableThumb_DragDelta;
            DraggableThumb.PreviewMouseLeftButtonUp += DraggableThumb_Click;

        }

        private void DraggableThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            left = DraggableThumb.Margin.Left + e.HorizontalChange;
            top = DraggableThumb.Margin.Top + e.VerticalChange;

            if (left < 0) left = 0;
            if (top < 0) top = 0;

            DraggableThumb.Margin = new Thickness(left, top, 0, 0);
        }

        private void DraggableThumb_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            MessageBox.Show("Вы нажали на рекламу!", "Внимание", MessageBoxButton.OK);
        }


        private void LoadArtists()
        {
            var artists = new[]
            {
                new 
                { 
                    Name = "Adele", 
                    Genre = "Поп / Соул", 
                    Image = "C:/Users/Susik/source/repos/MusicLibraryApp/Resources/Artists/adele.jpg", 
                    Description = "Британская певица и автор песен, обладательница множества премий Grammy."
                },
                new 
                { 
                    Name = "Imagine Dragons", 
                    Genre = "Рок / Поп", 
                    Image = "C:\\Users\\Susik\\source\\repos\\MusicLibraryApp\\Resources\\Artists\\imaginedragons.jpg", 
                    Description = "Американская рок-группа, известная своими хитами Thunder и Believer."
                },
                new 
                { 
                    Name = "Billie Eilish", 
                    Genre = "Поп / Альтернативный", 
                    Image = "C:\\Users\\Susik\\source\\repos\\MusicLibraryApp\\Resources\\Artists\\billieeilish.jpg", 
                    Description = "Американская певица и автор песен, известна своим уникальным стилем."
                },
                new 
                { 
                    Name = "Coldplay", 
                    Genre = "Рок / Поп", 
                    Image = "C:\\Users\\Susik\\source\\repos\\MusicLibraryApp\\Resources\\Artists\\coldplay.jpg", 
                    Description = "Британская рок-группа, авторы мировых хитов Clocks и Viva la Vida."
                }
            };

            foreach (var artist in artists)
            {
                StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
                Image img = new Image { Source = new BitmapImage(new Uri(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, artist.Image))), Width = 100, Height = 100, Margin = new Thickness(20) };
                TextBlock txt = new TextBlock { Text = $"{artist.Name} ({artist.Genre})", FontSize = 24, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(221, 118, 253)), FontWeight = FontWeights.SemiBold };
                txt.ToolTip = artist.Description;

                panel.Children.Add(img);
                panel.Children.Add(txt);

                panel.MouseLeftButtonDown += (s, e) =>
                {
                    var detailWindow = new ArtistDetailWindow(artist.Name, artist.Genre, artist.Description, artist.Image);
                    detailWindow.Owner = Window.GetWindow(this);
                    detailWindow.ShowDialog();
                };

                ArtistsPanel.Children.Add(panel);
            }
        }
    }
}
