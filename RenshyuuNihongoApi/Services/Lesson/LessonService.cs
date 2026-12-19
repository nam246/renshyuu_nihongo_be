using Microsoft.EntityFrameworkCore;
using RenshyuuNihongoApi.Data;
using RenshyuuNihongoApi.DTOs;
using RenshyuuNihongoApi.DTOs.Lesson;

namespace RenshyuuNihongoApi.Services.Lesson;

public class LessonService : ILessonService
{
    private readonly ILogger<LessonService> _logger;
    private readonly AppDbContext _context;

    public LessonService(AppDbContext context, ILogger<LessonService> logger)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<PagedResultDto<LessonResponseDto>> FindAllAsync(LessonQueryParams lessonQueryParams,
        CancellationToken cancellationToken)
    {
        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(x => x.Kanjis)
            .Include(x => x.Grammars)
            .Include(x => x.Vocabularies)
            .Where(x => lessonQueryParams.Level == null || x.Level == lessonQueryParams.Level)
            .Where(x => lessonQueryParams.Source == null || x.Source == lessonQueryParams.Source)
            .Select(x => new LessonResponseDto
            {
                Id = x.Id,
                LessonNumber = x.LessonNumber,
                Title = x.Title,
                Level = x.Level,
                Source = x.Source,
                Vocabularies = x.Vocabularies,
                Kanjis = x.Kanjis,
                Grammars = x.Grammars,
            })
            .OrderBy(x => x.LessonNumber)
            .ToListAsync(cancellationToken);

        var totalCount = await _context.Lessons.CountAsync(cancellationToken);

        return new PagedResultDto<LessonResponseDto>
        {
            Items = lessons,
            TotalCount = totalCount,
        };
    }

    public async Task<LessonResponseDto> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new LessonResponseDto
            {
                Id = v.Id,
                LessonNumber = v.LessonNumber,
                Title = v.Title,
                Level = v.Level,
                Source = v.Source,
                Vocabularies = v.Vocabularies,
                Kanjis = v.Kanjis,
                Grammars = v.Grammars,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lesson == null)
        {
            _logger.LogWarning("Vocabulary with Id {Id} not found", id);
            throw new KeyNotFoundException($"Vocabulary with Id {id} not found");
        }

        return lesson;
    }

    public async Task<LessonResponseDto> CreateAsync(LessonCreateDto lessonCreateDto,
        CancellationToken cancellationToken)
    {
        var newLesson = new RenshyuuNihongoApi.Models.Lesson
        {
            LessonNumber = lessonCreateDto.LessonNumber,
            Level = lessonCreateDto.Level,
            Source = lessonCreateDto.Source,
        };

        await _context.Lessons.AddAsync(newLesson, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new LessonResponseDto
        {
            Id = newLesson.Id,
            Title =  newLesson.Title,
            LessonNumber = newLesson.LessonNumber,
            Level = newLesson.Level,
            Source = newLesson.Source,
        };
    }

    public async Task<LessonResponseDto> UpdateAsync(LessonUpdateDto lessonUpdateDto, Guid id,
        CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
                         .FindAsync([id], cancellationToken)
                     ?? throw new KeyNotFoundException($"Lesson with id {id} not found");

        lesson.Title = lessonUpdateDto.Title;
        lesson.Level = lessonUpdateDto.Level;
        lesson.Source = lessonUpdateDto.Source;
        
        await _context.SaveChangesAsync(cancellationToken);

        return new LessonResponseDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Level = lesson.Level,
            Source = lesson.Source,
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
            .AsNoTracking()
            .Where(v => v.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (lesson == null)
        {
            throw new KeyNotFoundException($"Lesson with Id {id} not found");
        }

        await _context.Lessons.Where(v => v.Id == id).ExecuteDeleteAsync(cancellationToken);
        return true;
    }
}