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

        private readonly IOptionService _OptionService;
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

        public DialogOfVocabularyViewModel(Action onclose, IOptionService optionservice, IShowDialogService showDialogService)
        {
            _closeDialogAction = onclose;

            _OptionService = optionservice;
            _ShowDialogService = showDialogService;

            CefrList = new ObservableCollection<CefrItem>(_OptionService.GetCefr());

            TypeOfWord = new ObservableCollection<TypeOfWord>(_OptionService.GetTypeOfWord());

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
            SelectedTypeOfWords = _OptionService.ToggleTypeOfWord(item, selectedTypeSet);
        }

        // 2.Select CEFR item
        [RelayCommand]
        private void SelectCefr(CefrItem item)
        {
            SelectedCefr = _OptionService.ToggleCefr(item, CefrList);
        }

        // 1. close dialog
        [RelayCommand]
        private void CloseDialogVocab()
        {
            _closeDialogAction?.Invoke();
        }


    }
}
