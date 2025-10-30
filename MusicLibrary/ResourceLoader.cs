using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

namespace MusicLibraryApp.Themes
{
    public static class ResourceLoader
    {
        public static ResourceDictionary LoadGeneric()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourcePath = "ClassLibrary1.Themes.Themes.Generic.xaml";

            Stream stream = assembly.GetManifestResourceStream(resourcePath);
            if (stream == null)
            {
                throw new Exception($"Cannot find embedded resource: {resourcePath}");
            }

            using (stream)
            {
                return (ResourceDictionary)XamlReader.Load(stream);
            }
        }
    }
}