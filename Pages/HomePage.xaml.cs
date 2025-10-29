using System.IO;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows;
using System.Linq;
using System;
using System.Text.RegularExpressions;

namespace MusicLibraryApp.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();

            LoadTextWithSections();

            this.Loaded += (s, e) => StartTextAnimation();
        }

        private void LoadTxt_Click(object sender, RoutedEventArgs e)
        {
            LoadTextWithSections();
        }

        private void LoadXaml_Click(object sender, RoutedEventArgs e)
        {
            LoadXamlFile("MusicData.xaml");
        }

        private void LoadHtml_Click(object sender, RoutedEventArgs e)
        {
            LoadHtmlFile("MusicData.html");
        }

        private void LoadTextWithSections()
        {
            HtmlViewer.Visibility = Visibility.Collapsed;
            TextDisplay.Visibility = Visibility.Visible;

            string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "MusicData.txt");
            if (!File.Exists(filePath))
            {
                TextDisplay.Document = new FlowDocument(new Paragraph(new Run("Файл MusicData.txt не найден.")));
                return;
            }

            string[] rawLines = File.ReadAllLines(filePath);
            var lines = rawLines.Select(l => l?.Trim()).ToArray();

            var doc = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 16,
                PagePadding = new Thickness(10)
            };

            System.Collections.Generic.List<System.Collections.Generic.List<string>> blocks =
                new System.Collections.Generic.List<System.Collections.Generic.List<string>>();
            System.Collections.Generic.List<string> current = null;

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    if (current != null && current.Count > 0)
                    {
                        blocks.Add(current);
                        current = null;
                    }
                }
                else
                {
                    if (current == null) current = new System.Collections.Generic.List<string>();
                    current.Add(line);
                }
            }
            if (current != null && current.Count > 0) blocks.Add(current);

            foreach (var block in blocks)
            {
                if (block.Count == 0) continue;

                string header = block[0];
                var headerParagraph = new Paragraph(new Run(header))
                {
                    FontSize = 20,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.DarkSlateBlue,
                    Margin = new Thickness(0, 12, 0, 6)
                };
                doc.Blocks.Add(headerParagraph);

                if (block.Count > 1)
                {
                    var list = new System.Windows.Documents.List
                    {
                        MarkerStyle = TextMarkerStyle.Decimal,
                        Margin = new Thickness(20, 0, 0, 6)
                    };
                    for (int i = 1; i < block.Count; i++)
                    {
                        var li = new ListItem(new Paragraph(new Run(block[i])) { Margin = new Thickness(0, 2, 0, 2) });
                        list.ListItems.Add(li);
                    }
                    doc.Blocks.Add(list);
                }
            }

            TextDisplay.Document = doc;
        }


        public void LoadXamlFile(string fileName)
        {

            HtmlViewer.Visibility = Visibility.Collapsed;
            TextDisplay.Visibility = Visibility.Visible;

            string filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
            if (File.Exists(filePath))
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                {
                    FlowDocument doc = (FlowDocument)XamlReader.Load(fs);
                    TextDisplay.Document = doc;
                }
            }
        }

        public void LoadHtmlFile(string fileName)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
            if (File.Exists(filePath))
            {
                TextDisplay.Visibility = Visibility.Collapsed;
                HtmlViewer.Visibility = Visibility.Visible;

                HtmlViewer.Navigate(new Uri(filePath));
            }
            else
            {
                HtmlViewer.Visibility = Visibility.Collapsed;
                TextDisplay.Visibility = Visibility.Visible;
                TextDisplay.Document = new FlowDocument(new Paragraph(new Run("Файл HTML не найден.")));
            }
        }

        private void StartTextAnimation()
        {
            if (ScrollingText == null || string.IsNullOrWhiteSpace(ScrollingText.Text))
                return;
            var formattedText = new FormattedText(
                ScrollingText.Text,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    ScrollingText.FontFamily,
                    ScrollingText.FontStyle,
                    ScrollingText.FontWeight,
                    ScrollingText.FontStretch),
                ScrollingText.FontSize,
                Brushes.Black,
                VisualTreeHelper.GetDpi(this).PixelsPerDip
            );

            double textWidth = formattedText.WidthIncludingTrailingWhitespace;

            DoubleAnimation animation = new DoubleAnimation
            {
                From = ActualWidth,
                To = -textWidth,
                Duration = new Duration(System.TimeSpan.FromSeconds(15)),
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            TranslateTransform transform = new TranslateTransform();
            ScrollingText.RenderTransform = transform;

            transform.BeginAnimation(TranslateTransform.XProperty, animation);
        }
        
        private void Find_Click(object sender, RoutedEventArgs e)
        {
            string searchText = InputDialog.Show("Введите текст для поиска:", "Найти");
            if (string.IsNullOrEmpty(searchText)) return;

            HighlightText(searchText);
        }

        private void Replace_Click(object sender, RoutedEventArgs e)
        {
            string searchText = InputDialog.Show("Введите текст для поиска:", "Заменить - Найти");
            if (string.IsNullOrEmpty(searchText)) return;

            string replaceText = InputDialog.Show("Введите текст для замены:", "Заменить - Ввод");
            if (replaceText == null) return;

            TextRange documentRange = new TextRange(TextDisplay.Document.ContentStart, TextDisplay.Document.ContentEnd);
            documentRange.Text = Regex.Replace(documentRange.Text, Regex.Escape(searchText), replaceText, RegexOptions.IgnoreCase);

            HighlightText(replaceText); 
            MessageBox.Show("Замена завершена.", "Заменить");
        }

        private void HighlightText(string searchText)
        {
            TextRange documentRange = new TextRange(TextDisplay.Document.ContentStart, TextDisplay.Document.ContentEnd);
            documentRange.ClearAllProperties(); 

            TextPointer pointer = TextDisplay.Document.ContentStart;

            while (pointer.CompareTo(TextDisplay.Document.ContentEnd) < 0)
            {
                if (pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = pointer.GetTextInRun(LogicalDirection.Forward);
                    foreach (Match match in Regex.Matches(textRun, Regex.Escape(searchText), RegexOptions.IgnoreCase))
                    {
                        TextPointer start = pointer.GetPositionAtOffset(match.Index);
                        TextPointer end = start.GetPositionAtOffset(match.Length);
                        new TextRange(start, end).ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Yellow);
                    }
                }
                pointer = pointer.GetNextContextPosition(LogicalDirection.Forward);
            }
        }
        
    }
}
