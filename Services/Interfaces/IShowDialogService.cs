using Bingoly.Models;
using Bingoly.ViewModels;

namespace Bingoly.Services.Interfaces
{
    public interface IShowDialogService
    {
        DialogOfVocabularyViewModel ShowDialogVocab(string icon, string title, Action onClose);
        DialogOfCategoryViewModel ShowDialogCategory(Action<Category?> onClose);
    }
}
