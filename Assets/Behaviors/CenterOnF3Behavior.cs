using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Input;

namespace Bingoly.Assets.Behaviors
{
    public class CenterOnF3Behavior : Behavior<Window>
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
            if (e.Key == Key.F3)
            {
                CenterWindow();
                e.Handled = true;
            }
        }

        private void CenterWindow()
        {
            var workArea = SystemParameters.WorkArea;

            AssociatedObject.Left = workArea.Left + (workArea.Width - AssociatedObject.Width) / 2;
            AssociatedObject.Top = workArea.Top + (workArea.Height - AssociatedObject.Height) / 2;
        }
    }
}