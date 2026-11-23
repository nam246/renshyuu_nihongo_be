namespace RenshyuuNihongoApi.DTOs.Lesson;

using RenshyuuNihongoApi.Enums;

public class LessonQueryParams : QueryParams
{
    public Level? Level { get; set; }
}