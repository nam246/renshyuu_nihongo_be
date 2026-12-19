using System.ComponentModel.DataAnnotations;
using RenshyuuNihongoApi.Enums;
using RenshyuuNihongoApi.Models.Base;
using RenshyuuNihongoApi.Models.Shared;

namespace RenshyuuNihongoApi.Models;

public class Grammar : BaseModel
{
    public string Pattern { get; set; } = null!;
    public string Structure { get; set; } = null!;
    public string Meaning { get; set; } = null!;
    public string? Explanation { get; set; }
    public Level Level { get; set; }
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Example> Examples { get; set; } = new List<Example>();
    public ICollection<Review> Bookmarks { get; set; } = new List<Review>();
}