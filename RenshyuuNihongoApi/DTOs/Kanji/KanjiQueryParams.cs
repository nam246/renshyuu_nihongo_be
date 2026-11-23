namespace RenshyuuNihongoApi.DTOs;

using RenshyuuNihongoApi.Enums;

public class KanjiQueryParams : QueryParams
{
    public WordType? WordType { get; set; }
    public Level? Level { get; set; }
    public string? LessonId { get; set; }
}