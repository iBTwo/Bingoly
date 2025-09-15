using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Input;

namespace Bingoly.Assets.Behaviors
{
    public class ToggleFullscreenOnF2Behavior : Behavior<Window>
    {

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.KeyDown += OnKeyDown;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.KeyDown -= OnKeyDown;
            base.OnDetaching();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F2)
            {
                if (AssociatedObject.WindowState == WindowState.Maximized)
                {
                    AssociatedObject.WindowState = WindowState.Normal;
                }
                else
                {
                    AssociatedObject.WindowState = WindowState.Maximized;
                }
                e.Handled = true;
            }
        }
    }
}