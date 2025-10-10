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
        private readonly IVocabularyService _VocabularyService;
        private readonly EstablishViewModel _establishViewModel;

        public ShowDialogService
        (
            IDialogOfVocabService dialogOfVacab,
            ICategoryService categoryService,
            IVocabularyService vocabularyService,
            EstablishViewModel establishViewModel
        )
        {
            _DialogOfVacab = dialogOfVacab;
            _CategoryService = categoryService;
            _VocabularyService = vocabularyService;
            _establishViewModel = establishViewModel;
        }
        public DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action<VocabularyItemDetailDTO?> callback)
        {
            var dialog = new DialogOfVocabularyViewModel(callback, _DialogOfVacab, this, _CategoryService, _establishViewModel);
            dialog.Icon = icon;
            dialog.Title = title;
            return dialog;
        }

        public DialogOfCategoryViewModel ShowDialogCategory(Action<Category?> callback)
        {
            return new DialogOfCategoryViewModel(callback, _CategoryService);
        }

        public DialogConfirmViewModel ShowDialogConfirm(Action<int?> callback)
        {
            return new DialogConfirmViewModel(callback, _VocabularyService);
        }

        public DialogConfirm2ViewModel ShowDialogConfirm2(Action<bool> callback)
        {
            return new DialogConfirm2ViewModel(callback);
        }

        public DialogListCategoryViewModel ShowDialogListCategory(Action<Category?> callBack)
        {
            return new DialogListCategoryViewModel(callBack, _CategoryService);
        }
    }
}
