using Bingoly.Models;
using System.Collections.ObjectModel;

namespace Bingoly.Services.Interfaces
{
    public interface IOptionService
    {
        IEnumerable<CefrItem> GetCefr();
        IEnumerable<TypeOfWord> GetTypeOfWord();
        string ToggleCefr(CefrItem item, ObservableCollection<CefrItem> CefrList);
        string ToggleTypeOfWord(TypeOfWord item, HashSet<string> selectedTypeSet);


    }
}