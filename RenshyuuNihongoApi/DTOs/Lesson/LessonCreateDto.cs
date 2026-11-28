using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs.Lesson;

public class LessonCreateDto
{
    public int LessonNumber { get; set; }
    public Source Source { get; set; } = Source.OTHER;
    public Level Level { get; set; } = Level.N5;
}