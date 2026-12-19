using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.DTOs.Lesson;

namespace RenshyuuNihongoApi.Services.Lesson;

public interface ILessonService
{
    Task<PagedResultDto<LessonResponseDto>> FindAllAsync(LessonQueryParams lessonQueryParams, CancellationToken cancellationToken);
    Task<LessonResponseDto> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<LessonResponseDto> CreateAsync(LessonCreateDto dto, CancellationToken cancellationToken);
    Task<LessonResponseDto> UpdateAsync(LessonUpdateDto dto, Guid id, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}