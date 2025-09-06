using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogOfCategoryViewModel : ObservableObject
    {

        private Action<Category?> _callback;

        private readonly ICategoryService _categoryService;

        public string? CategoryName { get; set; }

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public DialogOfCategoryViewModel(Action<Category?> callback, ICategoryService categoryService)
        {
            _callback = callback;
            _categoryService = categoryService;
            System.Diagnostics.Debug.WriteLine("----------------------Create DialogOfCategoryViewModel----------------------");
        }
        ~DialogOfCategoryViewModel()
        {
            System.Diagnostics.Debug.WriteLine("----------------------GC đã thu hồi DialogOfCategoryViewModel----------------------");
        }

        // 1. Close dialog
        [RelayCommand]
        private void CloseDialogCategory()
        {
            _callback?.Invoke(null);
            _callback = null!;
        }
        [RelayCommand]
        private void KeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                CloseDialogCategory();
            }
        }
        // 2. Add category
        [RelayCommand]
        private async Task AddCategory()
        {
            CategoryName = CategoryName?.Trim();

            var newCategory = new Category
            {
                CategoryName = CategoryName!
            };

            ErrorMessage = await _categoryService.AddCategoryAsync(newCategory);

            if (string.IsNullOrEmpty(ErrorMessage))
            {
                _callback?.Invoke(newCategory);
                _callback = null!;
            }
        }

    }
}
