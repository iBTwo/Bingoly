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
            AssociatedObject.TextChanged += OnTextChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= OnLoaded;
            AssociatedObject.IsEnabledChanged -= OnIsEnabledChanged;
            AssociatedObject.TextChanged -= OnTextChanged;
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

        private void OnTextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Only move cursor to end if it's not already there (avoid unnecessary operations)
            if (AssociatedObject.SelectionStart != AssociatedObject.Text.Length)
            {
                AssociatedObject.Dispatcher.BeginInvoke(() =>
                {
                    AssociatedObject.SelectionStart = AssociatedObject.Text.Length;
                });
            }
        }
    }
}