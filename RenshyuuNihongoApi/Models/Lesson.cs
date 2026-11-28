using System.ComponentModel.DataAnnotations;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models;

public class Lesson : BaseModel
{
    public string Title { get; set; } = "";
    public int LessonNumber { get; set; }
    public Source Source { get; set; } = Source.OTHER;
    public Level Level { get; set; } = Level.N5;
    public ICollection<Vocabulary> Vocabularies { get; set; } = new List<Vocabulary>();
    public ICollection<Grammar> Grammars { get; set; } = new List<Grammar>();
    public ICollection<Kanji> Kanjis { get; set; } = new List<Kanji>();
}