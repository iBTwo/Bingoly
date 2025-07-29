using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using System.Collections.ObjectModel;

namespace Bingoly.Services.Implementations
{
    public class DialogOfVocabService : IDialogOfVocabService
    {
        // 1. get all CEFR levels
        public IEnumerable<CefrItem> GetCefr()
        {
            return Enum.GetValues<CEFR>().Select(level =>
            {
                return new CefrItem
                {
                    CEFR = level.ToString(),
                    Color = GetColorBy_CEFR(level),
                };
            });
        }

        // 2. get all types of words
        public IEnumerable<TypeOfWord> GetTypeOfWord()
        {
            return Enum.GetValues<VocabularyType>().Select(type =>
            {
                return new TypeOfWord
                {
                    Type = type.ToString(),
                    Color = GetColorBy_TypeOfWord(type),
                };
            });
        }

        // 3. toggle CEFR item selection
        public string ToggleCefr(CefrItem item, ObservableCollection<CefrItem> CefrList)
        {
            if (item.IsSelected)
            {
                // Nếu đã chọn rồi, thì bỏ chọn
                item.IsSelected = false;
                return null!;
            }
            else
            {
                // Bỏ chọn tất cả trước
                foreach (var x in CefrList)
                {
                    x.IsSelected = false;
                }

                // Chọn item mới
                item.IsSelected = true;
                return item.CEFR!;
            }

        }

        //4 . toggle type of word selection
        public string ToggleTypeOfWord(TypeOfWord item, HashSet<string> selectedTypeSet)
        {
            if (item.IsSelected)
            {
                item.IsSelected = false;
                selectedTypeSet.Remove(item.Type!);
            }
            else
            {
                item.IsSelected = true;
                selectedTypeSet.Add(item.Type!);
            }

            // Sắp xếp lại theo thứ tự chuẩn
            var order = new[] { VocabularyType.Noun.ToString(), VocabularyType.Verb.ToString(), VocabularyType.Adjective.ToString(), VocabularyType.Adverb.ToString() };

            return string.Join(", ", selectedTypeSet.OrderBy(index => Array.IndexOf(order, index)));
        }


        // function to get color by type of word
        private static string GetColorBy_TypeOfWord(VocabularyType type) => type switch
        {
            VocabularyType.Noun => "#0074D9",
            VocabularyType.Verb => "#0E8D1C",
            VocabularyType.Adjective => "#7509B3",
            VocabularyType.Adverb => "#965D0E",
            _ => "#FFFFFF"
        };


        // function to get color by CEFR level
        public string GetColorBy_CEFR(CEFR level)
        {
            return level switch
            {
                CEFR.A1 => "#1857B4",
                CEFR.A2 => "#0F9273",
                CEFR.B1 => "#AFAA05",
                CEFR.B2 => "#B44A13",
                CEFR.C1 => "#81185E",
                CEFR.C2 => "#8F0B0B",
                _ => "#FFFFFF"
            };
        }


    }
}
