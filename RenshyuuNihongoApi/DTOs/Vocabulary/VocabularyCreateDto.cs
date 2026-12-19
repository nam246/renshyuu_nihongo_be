using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.DTOs;

public class VocabularyCreateDto
{
    public string Word { get; set; } = string.Empty;
    public string Kana { get; set; } = string.Empty;
    public string Romaji { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public WordType WordType { get; set; }
    public Level Level { get; set; }
    public Guid? LessonId { get; set; }
    public ICollection<Example> Examples { get; set; } = new List<Example>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}