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

        public async Task<IEnumerable<VocabularyItemDTO>> GetAllVocabulariesAsync(int skip, int take)
        {
            var data = await _Context.Vocabularies.AsNoTracking()
                                                  .OrderByDescending(xuanly => xuanly.CreatedDate)
                                                  .Skip(skip)
                                                  .Take(take)
                                                  .ToListAsync();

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
                TotalStudyCount = xuanly.TotalStudyCount,
                IsFavorite = xuanly.IsFavorite
            });
        }

    }
}
