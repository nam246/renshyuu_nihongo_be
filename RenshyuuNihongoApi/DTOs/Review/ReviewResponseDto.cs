using RenshyuuNihongoApi.Models;

namespace RenshyuuNihongoApi.DTOs.Review;

public class ReviewResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public VocabularyResponseDto? Vocabulary { get; set; }
    public GrammarResponseDto? Grammar { get; set; }
    public KanjiResponseDto? Kanji { get; set; }
}