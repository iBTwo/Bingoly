using Bingoly.Assets;
using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bingoly.Services.Implementations
{
    public partial class VocabularyService : IVocabularyService
    {

        private readonly ApplicationDbContext _Context;

        public VocabularyService(ApplicationDbContext context)
        {
            _Context = context;
        }

        public async Task<IEnumerable<VocabularyItemDTO>> GetAllVocabulariesAsync(int skip, int take, string? searchText, string? cefrFilter, string? wordTypeFilter, string? statusFilter, int categoryFilter)
        {
            var query = _Context.Vocabularies.AsNoTracking();

            // search
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(xuanly => EF.Functions.Like(xuanly.EnglishWord, $"%{searchText}%"));
            }

            // filter by CEFR level
            if (cefrFilter != "Tất cả CEFR")
            {
                if (cefrFilter == "Chưa xác định")
                {
                    query = query.Where(xuanly => xuanly.CefrLevel == "-");
                }
                else
                {
                    query = query.Where(xuanly => xuanly.CefrLevel == cefrFilter);
                }
            }

            // filter by word type
            if (wordTypeFilter != "Tất cả loại từ")
            {
                if (wordTypeFilter == "Chưa xác định")
                {
                    query = query.Where(xuanly => xuanly.WordType == "-");
                }
                else
                {
                    query = query.Where(xuanly =>
                        EF.Functions.Like(xuanly.WordType, $"{wordTypeFilter},%") ||  // Bắt đầu
                        EF.Functions.Like(xuanly.WordType, $"%, {wordTypeFilter},%") ||  // Giữa
                        EF.Functions.Like(xuanly.WordType, $"%, {wordTypeFilter}") ||  // Cuối
                        xuanly.WordType == wordTypeFilter  // Chỉ có một từ
                    );
                }
            }

            // filter by status
            if (statusFilter != "Trạng thái")
            {
                switch (statusFilter)
                {
                    case "Yêu thích":
                        query = query.Where(xuanly => xuanly.IsFavorite == true);
                        break;
                    case "Thành thạo":
                        query = query.Where(xuanly => xuanly.Proficient >= 100);
                        break;
                    case "Đang học":
                        query = query.Where(xuanly => xuanly.Proficient < 100);
                        break;
                }
            }

            // filter by category
            if (categoryFilter != 0)
            {
                query = query.Where(xuanly => xuanly.CategoryId == categoryFilter);
            }

            var data = await query.OrderByDescending(xuanly => xuanly.CreatedDate).Skip(skip).Take(take).ToListAsync();

            return data.Select(xuanly => new VocabularyItemDTO
            {
                VocabularyId = xuanly.VocabularyId,
                EnglishWord = xuanly.EnglishWord,
                VietnameseWord = xuanly.VietnameseWord,
                Pronunciation = xuanly.Pronunciation,
                WordType = xuanly.WordType,
                CefrLevel = xuanly.CefrLevel,
                CorrectCount = xuanly.CorrectCount,
                WrongCount = xuanly.WrongCount,
                IsFavorite = xuanly.IsFavorite
            });
        }

        public async Task<bool?> UpdateFavoriteAsync(int vocabularyId, bool isFavorite)
        {
            try
            {
                var vocabulary = await _Context.Vocabularies.FindAsync(vocabularyId);
                if (vocabulary != null)
                {
                    vocabulary.IsFavorite = !isFavorite;
                    await _Context.SaveChangesAsync();
                    return vocabulary.IsFavorite;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<VocabularyItemDetailDTO?> GetVocabularyByIdAsync(int vocabularyId)
        {
            try
            {
                var vocabulary = await _Context.Vocabularies.Include(xuanly => xuanly.Category).AsNoTracking().FirstOrDefaultAsync(v => v.VocabularyId == vocabularyId);
                if (vocabulary != null)
                {
                    return new VocabularyItemDetailDTO
                    {
                        VocabularyId = vocabulary.VocabularyId,
                        EnglishWord = vocabulary.EnglishWord,
                        VietnameseWord = vocabulary.VietnameseWord,
                        Pronunciation = vocabulary.Pronunciation,
                        WordType = vocabulary.WordType,
                        CefrLevel = vocabulary.CefrLevel,
                        Note = vocabulary.Note,
                        CreatedDate = vocabulary.CreatedDate,
                        IsFavorite = vocabulary.IsFavorite,
                        CorrectCount = vocabulary.CorrectCount,
                        WrongCount = vocabulary.WrongCount,
                        TotalStudyCount = vocabulary.TotalStudyCount,
                        Proficient = vocabulary.Proficient,
                        CategoryId = vocabulary.CategoryId,
                        CategoryName = vocabulary.Category?.CategoryName ?? "Unknown"
                    };
                }
                return null;
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error retrieving vocabulary by ID.");
                return null;
            }
        }

        public async Task<int> DeleteVocabularyById(int vocabularyId)
        {
            try
            {
                var vocabulary = await _Context.Vocabularies.FindAsync(vocabularyId);
                if (vocabulary != null)
                {
                    _Context.Vocabularies.Remove(vocabulary);
                    await _Context.SaveChangesAsync();
                }
                return vocabularyId;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting vocabulary: {ex.Message}");
                return -1;
            }
        }
    }
}
