using Bingoly.Services.Interfaces;
using Bingoly.ViewModels;

namespace Bingoly.Services.Implementations
{
    public partial class ShowDialogService : IShowDialogService
    {
        private readonly IOptionService _OptionService;

        public ShowDialogService(IOptionService option)
        {
            _OptionService = option;

        }
        public DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action onClose)
        {
            var dialog = new DialogOfVocabularyViewModel(onClose, _OptionService, this);
            dialog.Icon = icon;
            dialog.Title = title;
            return dialog;
        }

        public DialogOfCategoryViewModel ShowDialogCategory(Action onClose)
        {
            return new DialogOfCategoryViewModel(onClose);

        }
    }
}
