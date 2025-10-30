using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MusicLibraryApp
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {

        public static void SetTheme(bool dark)
        {
            var colors = (ResourceDictionary)Current.Resources.MergedDictionaries[0];
            if (dark)
            {
                colors["LightBackground"] = (Color)ColorConverter.ConvertFromString("#1E1E1E");
                colors["LightForeground"] = (Color)ColorConverter.ConvertFromString("#F5F5F5");
            }
            else
            {
                colors["LightBackground"] = (Color)ColorConverter.ConvertFromString("#FFFDF6FF");
                colors["LightForeground"] = (Color)ColorConverter.ConvertFromString("#1A1A1A");
            }
        }
    }
}
