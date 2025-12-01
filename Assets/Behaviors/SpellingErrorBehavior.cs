using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;

namespace Bingoly.Assets.Behaviors
{
    public class SpellingErrorBehavior : Behavior<TextBox>
    {
        public static readonly DependencyProperty HasSpellingErrorProperty =
            DependencyProperty.Register(nameof(HasSpellingError), typeof(bool), typeof(SpellingErrorBehavior), new PropertyMetadata(false));

        public bool HasSpellingError
        {
            get => (bool)GetValue(HasSpellingErrorProperty);
            set => SetValue(HasSpellingErrorProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.TextChanged += OnTextChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.TextChanged -= OnTextChanged;
            base.OnDetaching();
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = (TextBox)sender;
            var spellingError = textBox.GetSpellingError(textBox.CaretIndex > 0 ? textBox.CaretIndex - 1 : 0);

            if (spellingError == null && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                for (int i = 0; i < textBox.Text.Length; i++)
                {
                    spellingError = textBox.GetSpellingError(i);
                    if (spellingError != null)
                        break;
                }
            }

            HasSpellingError = spellingError != null && !string.IsNullOrWhiteSpace(textBox.Text);
        }
    }
}
