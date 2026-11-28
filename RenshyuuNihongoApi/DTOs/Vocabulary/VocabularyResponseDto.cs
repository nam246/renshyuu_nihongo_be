using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Owned;

namespace RenshyuuNihongoApi.DTOs;

public class VocabularyResponseDto
{
    public Guid Id { get; set; }
    public string Word { get; set; } = string.Empty;
    public string Kana { get; set; } = string.Empty;
    public string Romaji { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public WordType WordType { get; set; }
    public Level Level { get; set; }
    public Guid? LessonId {get; set;}
    public ICollection<ExampleResponseDto> Examples { get; set; } = new List<ExampleResponseDto>();
    public ICollection<NoteResponseDto> Notes { get; set; } = new List<NoteResponseDto>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}