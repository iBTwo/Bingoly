using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;



namespace Bingoly.ViewModels
{
    public partial class DialogOfVocabularyViewModel : ObservableObject
    {
        private Action? _closeDialogAction;

        private readonly IDialogOfVocabService _DialogOfVocab;
        private readonly IShowDialogService _ShowDialogService;

        public string? Title { get; set; }

        public string? Icon { get; set; }

        public ObservableCollection<CefrItem> CefrList { get; }
        public ObservableCollection<TypeOfWord> TypeOfWord { get; }

        public string? SelectedCefr { get; set; } // add when saving to database

        public string? SelectedTypeOfWords { get; set; } // add when saving to database

        private readonly HashSet<string> selectedTypeSet = new();

        [ObservableProperty]
        private DialogOfCategoryViewModel? dialogOfCategoryViewModel;

        public DialogOfVocabularyViewModel(Action onclose, IDialogOfVocabService dialogOfVocab, IShowDialogService showDialogService)
        {
            _closeDialogAction = onclose;

            _DialogOfVocab = dialogOfVocab;
            _ShowDialogService = showDialogService;

            CefrList = new ObservableCollection<CefrItem>(_DialogOfVocab.GetCefr());

            TypeOfWord = new ObservableCollection<TypeOfWord>(_DialogOfVocab.GetTypeOfWord());

        }

        // 6. open dialog category
        [RelayCommand]
        private void OpenDialogCategory()
        {
            DialogOfCategoryViewModel = _ShowDialogService.ShowDialogCategory(() => DialogOfCategoryViewModel = null);
        }

        // 3.Select Type of word
        [RelayCommand]
        private void SelectTypeOfWord(TypeOfWord item)
        {
            SelectedTypeOfWords = _DialogOfVocab.ToggleTypeOfWord(item, selectedTypeSet);
        }

        // 2.Select CEFR item
        [RelayCommand]
        private void SelectCefr(CefrItem item)
        {
            SelectedCefr = _DialogOfVocab.ToggleCefr(item, CefrList);
        }

        // 1. close dialog
        [RelayCommand]
        private void CloseDialogVocab()
        {
            _closeDialogAction?.Invoke();
        }


    }
}
