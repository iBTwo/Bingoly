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
        public DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action onClose)
        {
            var dialog = new DialogOfVocabularyViewModel(onClose, _DialogOfVacab, this);
            dialog.Icon = icon;
            dialog.Title = title;
            return dialog;
        }

        public DialogOfCategoryViewModel ShowDialogCategory(Action onClose)
        {
            return new DialogOfCategoryViewModel(onClose, _CategoryService);

        }
    }
}
