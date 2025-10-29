using System.Windows.Input;

namespace MusicLibraryApp.Commands
{ 
    public static class CustomCommands
    {
        public static readonly RoutedUICommand Play = new RoutedUICommand(
            "Play Album", "Play", typeof(CustomCommands),
            new InputGestureCollection { new KeyGesture(Key.P, ModifierKeys.Control) });

        public static readonly RoutedUICommand Pause = new RoutedUICommand(
            "Pause Album", "Pause", typeof(CustomCommands),
            new InputGestureCollection { new KeyGesture(Key.Y, ModifierKeys.Control) });

        public static readonly RoutedUICommand Stop = new RoutedUICommand(
            "Stop Album", "Stop", typeof(CustomCommands),
            new InputGestureCollection { new KeyGesture(Key.S, ModifierKeys.Control) });
    }
}