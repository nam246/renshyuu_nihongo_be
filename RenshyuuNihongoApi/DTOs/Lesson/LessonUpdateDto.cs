using RenshyuuNihongoApi.Enums;

namespace RenshyuuNihongoApi.DTOs.Lesson;

public class LessonUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public Source Source { get; set; }
    public Level Level { get; set; }
}