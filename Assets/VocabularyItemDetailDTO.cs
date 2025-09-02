namespace Bingoly.Assets
{
    public class VocabularyItemDetailDTO : VocabularyItemDTO
    {
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; }
        public double Proficient { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
