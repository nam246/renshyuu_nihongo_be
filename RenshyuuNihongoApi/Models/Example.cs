using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models;

public class Example : BaseModel
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;

    public Guid? VocabularyId { get; set; }
    public Vocabulary? Vocabulary { get; set; }

    public Guid? GrammarId { get; set; }
    public Grammar? Grammar { get; set; }

    public Guid? KanjiId { get; set; }
    public Kanji? Kanji { get; set; }
}