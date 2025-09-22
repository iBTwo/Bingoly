using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Input;

namespace Bingoly.Assets.Behaviors
{
    public class SpaceKeyContinueBehavior : Behavior<FrameworkElement>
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
            if (e.Key == Key.Space && AssociatedObject.DataContext is ViewModels.PracticeWindowViewModel vm)
            {
                if (vm.ShowContinueButton && vm.ContinueCommand.CanExecute(null))
                {
                    vm.ContinueCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }
    }
}
