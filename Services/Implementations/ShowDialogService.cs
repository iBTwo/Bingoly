using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Bingoly.ViewModels;

namespace Bingoly.Services.Implementations
{
    public partial class ShowDialogService : IShowDialogService
    {
        private readonly IDialogOfVocabService _DialogOfVacab;
        private readonly ICategoryService _CategoryService;
        public ShowDialogService
        (
            IDialogOfVocabService dialogOfVacab,
            ICategoryService categoryService
        )
        {
            _DialogOfVacab = dialogOfVacab;
            _CategoryService = categoryService;
        }
        public DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action<VocabularyItemDetailDTO?> callback)
        {
            var dialog = new DialogOfVocabularyViewModel(callback, _DialogOfVacab, this, _CategoryService);
            dialog.Icon = icon;
            dialog.Title = title;
            return dialog;
        }

        public DialogOfCategoryViewModel ShowDialogCategory(Action<Category?> callback)
        {
            return new DialogOfCategoryViewModel(callback, _CategoryService);
        }

        public DialogConfirmViewModel ShowDialogConfirm(Action callback)
        {
            return new DialogConfirmViewModel(callback);
        }

    }
}
