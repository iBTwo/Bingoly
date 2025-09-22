using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;

namespace Bingoly.Assets.Behaviors
{
    public class AutoFocusBehavior : Behavior<TextBox>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Loaded += OnLoaded;
            AssociatedObject.IsEnabledChanged += OnIsEnabledChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= OnLoaded;
            AssociatedObject.IsEnabledChanged -= OnIsEnabledChanged;
            base.OnDetaching();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            AssociatedObject.Focus();
        }

        private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue)
            {
                AssociatedObject.Dispatcher.BeginInvoke(() => AssociatedObject.Focus());
            }
        }
    }
}