using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogOfCategoryViewModel : ObservableObject
    {
        private Action _closeDialogAction;

        private readonly ICategoryService _categoryService;

        public string? CategoryName { get; set; }

        [ObservableProperty]
        private string errorMessage = string.Empty;

        public DialogOfCategoryViewModel(Action close, ICategoryService categoryService)
        {
            _closeDialogAction = close;
            _categoryService = categoryService;
        }

        // 1. Close dialog
        [RelayCommand]
        private void CloseDialogCategory()
        {
            _closeDialogAction?.Invoke();
        }

        // 2. Add category
        [RelayCommand]
        private async Task AddCategory()
        {
            CategoryName = CategoryName?.Trim();

            ErrorMessage = await _categoryService.ValidateCategory(CategoryName!);
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }
            try
            {
                var newCategory = new Category
                {
                    CategoryName = CategoryName!
                };

                await _categoryService.AddCategoryAsync(newCategory);
                _closeDialogAction?.Invoke();
            }
            catch
            {
                ErrorMessage = "Lỗi rồi nhắn lại với người bán app để sửa nha ^.^";
            }
        }

    }
}
