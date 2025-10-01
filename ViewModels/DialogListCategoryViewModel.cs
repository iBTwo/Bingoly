using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Bingoly.ViewModels
{
    public partial class DialogListCategoryViewModel : ObservableObject
    {
        private readonly ICategoryService _categoryService;
        private Action<Category?> _callback;

        [ObservableProperty]
        private int totalCagegory;

        [ObservableProperty]
        private int totalVocabulariesWithCategory;

        public ObservableCollection<Category> Categories { get; } = new();

        public DialogListCategoryViewModel(Action<Category?> callback, ICategoryService categoryService)
        {
            _categoryService = categoryService;
            _callback = callback;
            _ = LoadCategoriesAsync();
        }

        [RelayCommand]
        private void Selected(Category category)
        {
            _callback?.Invoke(category);
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesWithVocabularyCountAsync();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }

        [RelayCommand]
        private void CloseDialog()
        {
            _callback.Invoke(null);
            _callback = null!;
        }
    }
}
