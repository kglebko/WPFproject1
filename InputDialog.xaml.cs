using System.Windows;

namespace MusicLibraryApp
{
    public partial class InputDialog : Window
    {
        public string InputText { get; private set; } = "";

        public InputDialog(string question, string title)
        {
            InitializeComponent();
            Title = title;
            PromptText.Text = question;
            InputBox.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            InputText = InputBox.Text;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        public static string Show(string question, string title)
        {
            InputDialog dialog = new InputDialog(question, title);
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.InputText : null;
        }
    }
}