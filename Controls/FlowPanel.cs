using System;
using System.Windows;
using System.Windows.Controls;

namespace MusicLibraryApp.Controls
{
    public class FlowPanel : Panel
    {
        public double HorizontalSpacing { get; set; } = 15;
        public double VerticalSpacing { get; set; } = 15;

        protected override Size MeasureOverride(Size availableSize)
        {
            double totalHeight = 0;
            double maxWidth = 0;

            foreach (UIElement child in InternalChildren)
            {
                child.Measure(availableSize);
                Size childSize = child.DesiredSize;

                totalHeight += childSize.Height + VerticalSpacing;
                maxWidth = Math.Max(maxWidth, childSize.Width);
            }

            if (InternalChildren.Count > 0)
                totalHeight -= VerticalSpacing; 

            return new Size(maxWidth, totalHeight);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double y = 0;

            foreach (UIElement child in InternalChildren)
            {
                Size childSize = child.DesiredSize;
                double x = (finalSize.Width - childSize.Width) / 2;

                child.Arrange(new Rect(new Point(x, y), childSize));
                y += childSize.Height + VerticalSpacing;
            }

            return finalSize;
        }
    }
}
