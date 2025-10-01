using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.ViewModels;

namespace Bingoly.Services.Interfaces
{
    public interface IShowDialogService
    {
        DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action<VocabularyItemDetailDTO?> onClose);
        DialogOfCategoryViewModel ShowDialogCategory(Action<Category?> onClose);
        DialogConfirmViewModel ShowDialogConfirm(Action<int?> onClose);
        DialogConfirm2ViewModel ShowDialogConfirm2(Action<bool> onClose);
        DialogListCategoryViewModel ShowDialogListCategory(Action<Category?> onClose);
    }
}
