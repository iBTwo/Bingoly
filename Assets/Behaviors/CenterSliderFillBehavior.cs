using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;

namespace Bingoly.Assets.Behaviors
{
    public class CenterSliderFillBehavior : Behavior<Slider>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Loaded += OnLoaded;
            AssociatedObject.ValueChanged += OnValueChanged;
            AssociatedObject.SizeChanged += OnSizeChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= OnLoaded;
            AssociatedObject.ValueChanged -= OnValueChanged;
            AssociatedObject.SizeChanged -= OnSizeChanged;
            base.OnDetaching();
        }

        private void OnLoaded(object sender, RoutedEventArgs e) => UpdateFill();
        private void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => UpdateFill();
        private void OnSizeChanged(object sender, SizeChangedEventArgs e) => UpdateFill();

        private void UpdateFill()
        {
            var template = AssociatedObject.Template;
            if (template == null) return;

            var leftFill = template.FindName("LeftFill", AssociatedObject) as FrameworkElement;
            var rightFill = template.FindName("RightFill", AssociatedObject) as FrameworkElement;
            if (leftFill == null || rightFill == null) return;

            var value = AssociatedObject.Value;
            var halfWidth = AssociatedObject.ActualWidth / 2;

            if (value < 0 && AssociatedObject.Minimum < 0)
            {
                leftFill.Width = halfWidth * (Math.Abs(value) / Math.Abs(AssociatedObject.Minimum));
                rightFill.Width = 0;
            }
            else if (value > 0 && AssociatedObject.Maximum > 0)
            {
                leftFill.Width = 0;
                rightFill.Width = halfWidth * (value / AssociatedObject.Maximum);
            }
            else
            {
                leftFill.Width = 0;
                rightFill.Width = 0;
            }
        }
    }
}
