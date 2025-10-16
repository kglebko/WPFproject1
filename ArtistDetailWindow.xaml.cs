using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace MusicLibraryApp
{
    public partial class ArtistDetailWindow : Window
    {
        public ArtistDetailWindow(string name, string genre, string description, string photoPath)
        {
            InitializeComponent();

            ArtistNameText.Text = name;
            ArtistGenreText.Text = genre;
            ArtistDescriptionText.Text = description;

            if (!string.IsNullOrEmpty(photoPath) && System.IO.File.Exists(photoPath))
            {
                ArtistPhoto.Source = new BitmapImage(new Uri(photoPath));
            }
        }
    }
}
