using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models.Shared;

public class Review : BaseModel
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid? VocabularyId { get; set; }
    public Vocabulary? Vocabulary { get; set; }

    public Guid? GrammarId { get; set; }
    public Grammar? Grammar { get; set; }

    public Guid? KanjiId { get; set; }
    public Kanji? Kanji { get; set; }
}