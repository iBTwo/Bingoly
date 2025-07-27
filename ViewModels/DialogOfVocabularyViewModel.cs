using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Bingoly.Models;
using Bingoly.Assets;



namespace Bingoly.ViewModels
{
    public partial class DialogOfVocabularyViewModel : ObservableObject
    {
        private Action? _closeDialogAction;

        public string? Title { get; set; }
        
        public string? Icon { get; set; }

        public ObservableCollection<CefrItem> CefrList { get; }
        public ObservableCollection<TypeOfWord> TypeOfWord { get; }

        [ObservableProperty]  // sẽ xóa khi lưu vào database vì không cần hiển thị trong UI
        private string? selectedCefr;

        [ObservableProperty] // sẽ xóa khi lưu vào database vì không cần hiển thị trong UI
        private string? selectedTypeOfWords;

        private readonly HashSet<string> _selectedTypeSet = new();

        [ObservableProperty]
        private DialogOfCategoryViewModel? dialogOfCategoryViewModel;

        public DialogOfVocabularyViewModel(Action close)
        {
            _closeDialogAction = close;

            CefrList = new ObservableCollection<CefrItem>(Enum.GetValues<CEFR>().Select(level =>
            {
                return new CefrItem
                {
                    CEFR = level.ToString(),
                    Color = GetColorBy_CEFR(level)
                };
            }));

            TypeOfWord = new ObservableCollection<TypeOfWord>(Enum.GetValues<VocabularyType>().Select(type =>
            {
                return new TypeOfWord
                {
                    Type = type.ToString(),
                    Color = GetColorBy_TypeOfWord(type)
                };
            }));

        }

        // 6. open dialog category
        [RelayCommand]
        private void AddCategory()
        {
            DialogOfCategoryViewModel = new DialogOfCategoryViewModel(() => DialogOfCategoryViewModel = null);
         
        }

        // 5. get color of Type of word
        private static string GetColorBy_TypeOfWord(VocabularyType type) => type switch
        {
            VocabularyType.Noun => "#0074D9",
            VocabularyType.Verb => "#0E8D1C",
            VocabularyType.Adjective => "#7509B3",
            VocabularyType.Adverb => "#965D0E",
            _ => "#FFFFFF"
        };

        // 4. get color of CEFR item
        private static string GetColorBy_CEFR(CEFR level) => level switch
        {
            CEFR.A1 => "#1857B4",
            CEFR.A2 => "#0F9273",
            CEFR.B1 => "#AFAA05",
            CEFR.B2 => "#B44A13",
            CEFR.C1 => "#81185E",
            CEFR.C2 => "#8F0B0B",
            _ => "#FFFFFF"
        };

        // 3.Select Type of word
        [RelayCommand]
        private void SelectTypeOfWord(TypeOfWord item)
        {
            if (item.IsSelected)
            {
                item.IsSelected = false;
                _selectedTypeSet.Remove(item.Type!);
            }
            else
            {
                item.IsSelected = true;
                _selectedTypeSet.Add(item.Type!);
            }

            // Sắp xếp lại theo thứ tự chuẩn
            var order = new[] { VocabularyType.Noun.ToString(), VocabularyType.Verb.ToString(), VocabularyType.Adjective.ToString(), VocabularyType.Adverb.ToString()};
            
            SelectedTypeOfWords = string.Join(", ", _selectedTypeSet.OrderBy(x => Array.IndexOf(order, x)));
        }

        // 2.Select CEFR item
        [RelayCommand]
        private void SelectCefr(CefrItem item)
        {
            if (item.IsSelected)
            {
                // Nếu đã chọn rồi, thì bỏ chọn
                item.IsSelected = false;
                SelectedCefr = null;
            }
            else
            {
                // Bỏ chọn tất cả trước
                foreach (var i in CefrList)
                {
                    i.IsSelected = false;
                }

                // Chọn item mới
                item.IsSelected = true;
                SelectedCefr = item.CEFR;
            }
        }

        // 1. close dialog
        [RelayCommand]
        private void CloseDialogVocab()
        {
            _closeDialogAction?.Invoke();
        }
    }
}
