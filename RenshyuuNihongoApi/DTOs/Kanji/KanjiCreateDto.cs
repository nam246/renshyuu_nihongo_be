using System.ComponentModel.DataAnnotations;
using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs;

public class KanjiCreateDto
{
    [Required, MaxLength(255)]
    public required string Character { get; set; }

    [Required, MaxLength(255)]
    public required string SinoVi { get; set; }

    [Required, MaxLength(255)]
    public required string Meaning { get; set; }
    public List<string> OnYomi { get; set; } = [];

    public List<string> KunYomi { get; set; } = [];


    [EnumDataType(typeof(Level))]
    public required Level Level { get; set; }

    [Range(1, 100)]
    public int? StrokeCount { get; set; }

    public required Guid LessonId { get; set; }
}