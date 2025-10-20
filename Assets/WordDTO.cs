namespace Bingoly.Assets
{
    public class WordDTO
    {
        public int VocabularyId { get; set; }
        public required string EnglishWord { get; set; }
        public required string VietnameseWord { get; set; }
        public required string Pronunciation { get; set; }
        public string? Note { get; set; }
        public double Proficient { get; set; }
        public int CorrectTracking { get; set; }
    }
}
