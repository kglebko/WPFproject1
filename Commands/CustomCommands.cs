using System.Windows.Input;

namespace MusicLibraryApp.Commands
{ 
    public static class CustomCommands
    {
        public static readonly RoutedUICommand Play = new RoutedUICommand(
            "Play Album", "Play", typeof(CustomCommands),
            new InputGestureCollection { 
                new KeyGesture(Key.P, ModifierKeys.Control),
                new KeyGesture(Key.Enter),
                new MouseGesture(MouseAction.LeftDoubleClick)
            });

        public static readonly RoutedUICommand Pause = new RoutedUICommand(
            "Pause Album", "Pause", typeof(CustomCommands),
            new InputGestureCollection { 
                new KeyGesture(Key.Y, ModifierKeys.Control),
                new KeyGesture(Key.Space)
            });

        public static readonly RoutedUICommand Stop = new RoutedUICommand(
            "Stop Album", "Stop", typeof(CustomCommands),
            new InputGestureCollection { 
                new KeyGesture(Key.S, ModifierKeys.Control),
                new KeyGesture(Key.Escape)
            });

        public static readonly RoutedUICommand DeleteAlbum = new RoutedUICommand(
            "Delete Album", "DeleteAlbum", typeof(CustomCommands),
            new InputGestureCollection { 
                new KeyGesture(Key.Delete),
                new KeyGesture(Key.D, ModifierKeys.Control)
            });
    }
}