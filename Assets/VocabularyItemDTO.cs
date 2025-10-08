using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.Assets
{
    public partial class VocabularyItemDTO : ObservableObject
    {
        [ObservableProperty]
        private bool isSelected;
        public int VocabularyId { get; set; }
        public string? EnglishWord { get; set; }
        public string? VietnameseWord { get; set; }
        public string? Pronunciation { get; set; }
        public string? WordType { get; set; }
        public string? CefrLevel { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public int TotalStudyCount { get; set; }
        public DateTime LastPracticedDate { get; set; }
        [ObservableProperty]
        private bool isFavorite;

        private static readonly Dictionary<string, string> TypeMap = new()
        {
            {"Noun", "N"}, {"Verb", "V"}, {"Adjective", "Adj"}, {"Adverb", "Adv"}
        };

        private string[]? _wordTypeArray;
        public string[] WordTypeArray
        {
            get
            {
                if (_wordTypeArray != null)
                {
                    return _wordTypeArray;
                }

                string[] parts = WordType!.Split(", ", StringSplitOptions.RemoveEmptyEntries);

                string[] result = new string[parts.Length];

                for (int i = 0; i < parts.Length; i++)
                {
                    if (TypeMap.ContainsKey(parts[i]))
                    {
                        result[i] = TypeMap[parts[i]];
                    }
                    else
                    {
                        result[i] = parts[i];
                    }
                }

                _wordTypeArray = result;

                return _wordTypeArray;
            }
        }
    }
}
