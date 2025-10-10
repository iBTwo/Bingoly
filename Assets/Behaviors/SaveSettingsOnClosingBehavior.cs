using Bingoly.ViewModels;
using Microsoft.Xaml.Behaviors;
using System.ComponentModel;
using System.Windows;

namespace Bingoly.Assets.Behaviors
{
    public class SaveSettingsOnClosingBehavior : Behavior<Window>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.Closing += OnWindowClosing;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Closing -= OnWindowClosing;
            base.OnDetaching();
        }

        private void OnWindowClosing(object? sender, CancelEventArgs e)
        {
            if (AssociatedObject.DataContext is MainViewModel mainViewModel)
            {
                mainViewModel.OnWindowClosing();
            }
        }
    }
}
