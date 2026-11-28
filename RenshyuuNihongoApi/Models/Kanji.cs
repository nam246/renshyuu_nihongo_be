using System.ComponentModel.DataAnnotations;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;

namespace RenshyuuNihongoApi.Models;
public class Kanji : BaseModel
{
    public string Character { get; set; } = string.Empty;
    public string SinoVi { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public List<string> OnYomi { get; set; } = [];
    public List<string> KunYomi { get; set; } = [];
    public Level Level { get; set; }
    public int? StrokeCount { get; set; }
    
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Example> Examples { get; set; } = new List<Example>();
    // public ICollection<VocabularyKanji> VocabularyKanjis { get; set; } = new List<VocabularyKanji>();
    public ICollection<Vocabulary> Vocabularies { get; set; } = new List<Vocabulary>();
}