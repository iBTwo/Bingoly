using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Bingoly.Views.Practice;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Bingoly.ViewModels
{
    public partial class DialogListCategoryViewModel : ObservableObject
    {
        private readonly ICategoryService _categoryService;
        private Action<Category?> _callback;
        private List<Category> _allCategories = new();

        [ObservableProperty]
        private int totalCagegory;

        [ObservableProperty]
        private int totalVocabulariesWithCategory;

        [ObservableProperty]
        private object? dialogConfirmView4;

        [ObservableProperty]
        private object? currentView;

        public string? SearchText { get; set; }

        public ObservableCollection<Category> Categories { get; } = new();

        public Category? SelectedCategory { get; set; }

        public string? EditingCategory { get; set; }

        [ObservableProperty]
        private string titleCategory = "Chỉnh sửa thể loại";

        [ObservableProperty]
        private string? error;

        public DialogListCategoryViewModel(Action<Category?> callback, ICategoryService categoryService)
        {
            _categoryService = categoryService;
            _callback = callback;
            _ = LoadCategoriesAsync();
        }

        [RelayCommand]
        private async Task DeleteCategory()
        {
            await _categoryService.DeleteCategoryAsync(SelectedCategory!.CategoryId);

            Categories.Remove(SelectedCategory);
            _allCategories.Remove(SelectedCategory);

            TotalCagegory = Categories.Count;

            DialogConfirmView4 = null;
        }

        [RelayCommand]
        private async Task UpdateCategory(int categoryId)
        {
            EditingCategory = EditingCategory!.Trim();

            if (string.IsNullOrWhiteSpace(EditingCategory))
            {
                Error = "Vui lòng nhập tên thể loại";
                return;
            }

            if (EditingCategory.Length > 20)
            {
                Error = "Vui lòng nhập dưới 20 ký tự";
                return;
            }

            var existingId = await _categoryService.GetCategoryIdByNameAsync(EditingCategory);
            if (existingId.HasValue && existingId.Value != categoryId)
            {
                Error = "Tên thể loại đã tồn tại";
                return;
            }

            await _categoryService.UpdateCategoryNameAsync(categoryId, EditingCategory);

            var categoryInList = Categories.FirstOrDefault(c => c.CategoryId == categoryId);

            var index = Categories.IndexOf(categoryInList!);
            Categories[index] = new Category
            {
                CategoryId = categoryId,
                CategoryName = EditingCategory,
                TotalVocabulary = categoryInList!.TotalVocabulary
            };
            SelectedCategory = Categories[index];

            var categoryInAll = _allCategories.FirstOrDefault(c => c.CategoryId == categoryId);

            categoryInAll!.CategoryName = EditingCategory;

            Error = null;
            DialogConfirmView4 = null;
        }

        [RelayCommand]
        private void Delete()
        {
            TitleCategory = "Xác nhận xóa";
            CurrentView = new CategoryDeleteView();
        }


        [RelayCommand]
        private void Edit()
        {
            EditingCategory = SelectedCategory!.CategoryName;
            CurrentView = new CategoryEditView();
        }

        [RelayCommand]
        private void Default()
        {
            TitleCategory = "Chỉnh sửa thể loại";
            CurrentView = new CategoryDefault();
        }

        [RelayCommand]
        private void CloseDiaLog2()
        {
            DialogConfirmView4 = null;
            Error = null;
        }

        [RelayCommand]
        private void Option(Category category)
        {
            DialogConfirmView4 = new DialogConfirmView4();
            SelectedCategory = category;
            CurrentView = new CategoryDefault();
        }

        [RelayCommand]
        private void Selected(Category category)
        {
            _callback?.Invoke(category);
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesWithVocabularyCountAsync();
            _allCategories = categories.ToList();

            foreach (var category in _allCategories)
            {
                Categories.Add(category);
            }
        }

        [RelayCommand]
        private void Search()
        {
            Categories.Clear();

            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _allCategories
                : _allCategories.Where(c => c.CategoryName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);

            foreach (var category in filtered)
            {
                Categories.Add(category);
            }
        }

        [RelayCommand]
        private void CloseDialog()
        {
            if (DialogConfirmView4 != null)
            {
                DialogConfirmView4 = null;
                Error = null;
                return;
            }

            _callback.Invoke(null);
            _callback = null!;
        }
    }
}
